using BE_DotNet8.Data;
using BE_DotNet8.DTOs.Questions;
using BE_DotNet8.Entities.Enums;
using BE_DotNet8.Entities;
using BE_DotNet8.Services.Interfaces;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using BE_DotNet8.AI.Interfaces;

namespace BE_DotNet8.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly AppDbContext _db;
        private readonly IKnowledgeRetriever _retriever;
        private readonly IAiSuggestionService _aiService;
        private readonly ILogger<QuestionService> _logger;

        public QuestionService(
            AppDbContext db,
            IKnowledgeRetriever retriever,
            IAiSuggestionService aiService,
            ILogger<QuestionService> logger)
        {
            _db = db;
            _retriever = retriever;
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<IReadOnlyList<QuestionSummaryDto>> GetAllAsync(
            QuestionQueryParams query,
            int currentUserId,
            bool isAdmin,
            CancellationToken ct = default)
        {
            IQueryable<Question> q = _db.Questions
                .AsNoTracking()
                .Include(x => x.AskedBy)
                .Include(x => x.AiSuggestions);

            // User chỉ xem câu hỏi của mình; Admin xem tất cả
            if (!isAdmin)
            {
                q = q.Where(x => x.AskedById == currentUserId);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var status = query.Status.Trim();
                q = q.Where(x => x.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                q = q.Where(x => x.Title.Contains(term) || x.Body.Contains(term));
            }

            var items = await q
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);

            return items.Select(x =>
            {
                var latest = x.AiSuggestions
                    .OrderByDescending(s => s.CreatedAt)
                    .ThenByDescending(s => s.Id)
                    .FirstOrDefault();

                return new QuestionSummaryDto(
                    x.Id,
                    x.Title,
                    x.Status,
                    x.AskedBy.FullName,
                    latest?.Confidence,
                    x.CreatedAt,
                    x.ReviewedAt
                );
            }).ToList();
        }

        public async Task<ServiceResult<QuestionDetailDto>> GetByIdAsync(
            int id,
            int currentUserId,
            bool isAdmin,
            CancellationToken ct = default)
        {
            var question = await LoadQuestionWithDetailsAsync(id, ct);
            if (question is null)
            {
                return ServiceResult<QuestionDetailDto>.NotFound("Question not found.");
            }

            if (!isAdmin && question.AskedById != currentUserId)
            {
                return ServiceResult<QuestionDetailDto>.Forbidden();
            }

            var dto = await MapToDetailDtoAsync(question, ct);
            return ServiceResult<QuestionDetailDto>.Ok(dto);
        }

        public async Task<QuestionDetailDto> SubmitAsync(
            CreateQuestionRequest request,
            int userId,
            CancellationToken ct = default)
        {
            var question = new Question
            {
                Title = request.Title.Trim(),
                Body = request.Body.Trim(),
                Status = QuestionConstants.Pending,
                AskedById = userId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Questions.Add(question);
            await _db.SaveChangesAsync(ct);

            await RunAiPipelineAsync(question, supersedeExisting: false, ct);
            await _db.SaveChangesAsync(ct);

            var loaded = await LoadQuestionWithDetailsAsync(question.Id, ct);
            return await MapToDetailDtoAsync(loaded!, ct);
        }

        public async Task<ServiceResult<QuestionDetailDto>> ApproveAsync(
            int id,
            int adminId,
            CancellationToken ct = default)
        {
            var question = await _db.Questions
                .Include(q => q.AiSuggestions)
                .FirstOrDefaultAsync(q => q.Id == id, ct);

            if (question is null)
            {
                return ServiceResult<QuestionDetailDto>.NotFound("Question not found.");
            }

            if (question.Status is QuestionConstants.Approved or QuestionConstants.Rejected)
            {
                return ServiceResult<QuestionDetailDto>.Conflict(
                    $"Cannot approve a question with status '{question.Status}'.");
            }

            var latestSuggestion = GetLatestSuggestion(question);
            if (latestSuggestion is null)
            {
                return ServiceResult<QuestionDetailDto>.Conflict(
                    "No AI suggestion exists to approve. Use edit-approve to provide a manual answer.");
            }

            question.Status = QuestionConstants.Approved;
            question.FinalAnswer = latestSuggestion.SuggestedAnswer;
            question.AdminNote = null;
            question.ReviewedById = adminId;
            question.ReviewedAt = DateTime.UtcNow;

            latestSuggestion.Decision = SuggestionDecisions.Approved;

            await _db.SaveChangesAsync(ct);

            var loaded = await LoadQuestionWithDetailsAsync(question.Id, ct);
            return ServiceResult<QuestionDetailDto>.Ok(await MapToDetailDtoAsync(loaded!, ct));
        }

        public async Task<ServiceResult<QuestionDetailDto>> EditApproveAsync(
            int id,
            EditApproveQuestionRequest request,
            int adminId,
            CancellationToken ct = default)
        {
            var question = await _db.Questions
                .Include(q => q.AiSuggestions)
                .FirstOrDefaultAsync(q => q.Id == id, ct);

            if (question is null)
            {
                return ServiceResult<QuestionDetailDto>.NotFound("Question not found.");
            }

            if (question.Status is QuestionConstants.Approved or QuestionConstants.Rejected)
            {
                return ServiceResult<QuestionDetailDto>.Conflict(
                    $"Cannot edit-approve a question with status '{question.Status}'.");
            }

            question.Status = QuestionConstants.Approved;
            question.FinalAnswer = request.FinalAnswer.Trim();
            question.AdminNote = string.IsNullOrWhiteSpace(request.AdminNote) ? null : request.AdminNote.Trim();
            question.ReviewedById = adminId;
            question.ReviewedAt = DateTime.UtcNow;

            // Cho phép edit-approve cả khi AI fail (NeedsManualReview, không có suggestion)
            var latestSuggestion = GetLatestSuggestion(question);
            if (latestSuggestion is not null)
            {
                latestSuggestion.Decision = SuggestionDecisions.Edited;
            }

            await _db.SaveChangesAsync(ct);

            var loaded = await LoadQuestionWithDetailsAsync(question.Id, ct);
            return ServiceResult<QuestionDetailDto>.Ok(await MapToDetailDtoAsync(loaded!, ct));
        }

        public async Task<ServiceResult<QuestionDetailDto>> RejectAsync(
            int id,
            RejectQuestionRequest request,
            int adminId,
            CancellationToken ct = default)
        {
            var question = await _db.Questions
                .Include(q => q.AiSuggestions)
                .FirstOrDefaultAsync(q => q.Id == id, ct);

            if (question is null)
            {
                return ServiceResult<QuestionDetailDto>.NotFound("Question not found.");
            }

            if (question.Status is QuestionConstants.Approved or QuestionConstants.Rejected)
            {
                return ServiceResult<QuestionDetailDto>.Conflict(
                    $"Cannot reject a question with status '{question.Status}'.");
            }

            question.Status = QuestionConstants.Rejected;
            question.FinalAnswer = null;
            question.AdminNote = request.Reason.Trim();
            question.ReviewedById = adminId;
            question.ReviewedAt = DateTime.UtcNow;

            var latestSuggestion = GetLatestSuggestion(question);
            if (latestSuggestion is not null)
            {
                latestSuggestion.Decision = SuggestionDecisions.Rejected;
            }

            await _db.SaveChangesAsync(ct);

            var loaded = await LoadQuestionWithDetailsAsync(question.Id, ct);
            return ServiceResult<QuestionDetailDto>.Ok(await MapToDetailDtoAsync(loaded!, ct));
        }

        public async Task<ServiceResult<QuestionDetailDto>> RegenerateSuggestionAsync(
            int id,
            CancellationToken ct = default)
        {
            var question = await _db.Questions
                .Include(q => q.AiSuggestions)
                .FirstOrDefaultAsync(q => q.Id == id, ct);

            if (question is null)
            {
                return ServiceResult<QuestionDetailDto>.NotFound("Question not found.");
            }

            if (question.Status is QuestionConstants.Approved or QuestionConstants.Rejected)
            {
                return ServiceResult<QuestionDetailDto>.Conflict(
                    $"Cannot regenerate AI suggestion for a finalized question ('{question.Status}').");
            }

            await RunAiPipelineAsync(question, supersedeExisting: true, ct);
            await _db.SaveChangesAsync(ct);

            var loaded = await LoadQuestionWithDetailsAsync(question.Id, ct);
            return ServiceResult<QuestionDetailDto>.Ok(await MapToDetailDtoAsync(loaded!, ct));
        }

        private async Task RunAiPipelineAsync(
            Question question,
            bool supersedeExisting,
            CancellationToken ct)
        {
            if (supersedeExisting)
            {
                foreach (var old in question.AiSuggestions.Where(s => s.Decision == SuggestionDecisions.Pending))
                {
                    old.Decision = SuggestionDecisions.Superseded;
                }
            }

            try
            {
                // 1. Retrieve top-K bài KB liên quan
                var matches = await _retriever.RetrieveAsync(
                    $"{question.Title} {question.Body}",
                    topK: 4,
                    ct);

                // 2. Gọi AI sinh gợi ý dựa trên các bài đã retrieve
                var aiResult = await _aiService.SuggestAnswerAsync(
                    question.Title,
                    question.Body,
                    matches,
                    ct);

                // 3. Validate sourceArticleIds (chỉ giữ ID thật sự nằm trong matches)
                var validIds = matches.Select(m => m.ArticleId).ToHashSet();
                var verifiedSourceIds = (aiResult.SourceArticleIds ?? [])
                    .Where(id => validIds.Contains(id))
                    .Distinct()
                    .ToList();

                var suggestion = new AiSuggestion
                {
                    QuestionId = question.Id,
                    SuggestedAnswer = aiResult.SuggestedAnswer.Trim(),
                    Confidence = Math.Clamp(aiResult.Confidence, 0m, 1m),
                    SourceArticleIdsJson = JsonSerializer.Serialize(verifiedSourceIds),
                    Reasoning = string.IsNullOrWhiteSpace(aiResult.Reasoning) ? null : aiResult.Reasoning.Trim(),
                    ModelUsed = aiResult.ModelUsed,
                    Decision = SuggestionDecisions.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                _db.AiSuggestions.Add(suggestion);
                question.Status = QuestionConstants.Suggested;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI suggestion pipeline failed for Question {QuestionId}", question.Id);
                question.Status = QuestionConstants.NeedsManualReview;
            }
        }

        private Task<Question?> LoadQuestionWithDetailsAsync(int id, CancellationToken ct)
        {
            return _db.Questions
                .AsNoTracking()
                .Include(q => q.AskedBy)
                .Include(q => q.ReviewedBy)
                .Include(q => q.AiSuggestions)
                .FirstOrDefaultAsync(q => q.Id == id, ct);
        }

        private async Task<QuestionDetailDto> MapToDetailDtoAsync(Question question, CancellationToken ct)
        {
            var orderedSuggestions = question.AiSuggestions
                .OrderByDescending(s => s.CreatedAt)
                .ThenByDescending(s => s.Id)
                .ToList();

            // Batch query tất cả sourceArticleIds để tránh N+1 query
            var allSourceIds = orderedSuggestions
                .SelectMany(s => ParseSourceIds(s.SourceArticleIdsJson))
                .Distinct()
                .ToList();

            var articleLookup = allSourceIds.Count == 0
                ? new Dictionary<int, SourceArticleRefDto>()
                : await _db.KnowledgeArticles
                    .AsNoTracking()
                    .Where(a => allSourceIds.Contains(a.Id))
                    .ToDictionaryAsync(
                        a => a.Id,
                        a => new SourceArticleRefDto(a.Id, a.Title, a.IsActive),
                        ct);

            var historyDtos = orderedSuggestions
                .Select(s =>
                {
                    var sources = ParseSourceIds(s.SourceArticleIdsJson)
                        .Where(articleLookup.ContainsKey)
                        .Select(id => articleLookup[id])
                        .ToList();

                    return new AiSuggestionDto(
                        s.Id,
                        s.SuggestedAnswer,
                        s.Confidence,
                        sources,
                        s.Reasoning,
                        s.ModelUsed,
                        s.Decision,
                        s.CreatedAt
                    );
                })
                .ToList();

            return new QuestionDetailDto(
                question.Id,
                question.Title,
                question.Body,
                question.Status,
                question.FinalAnswer,
                question.AdminNote,
                question.AskedById,
                question.AskedBy.FullName,
                question.ReviewedBy?.FullName,
                question.CreatedAt,
                question.ReviewedAt,
                LatestSuggestion: historyDtos.FirstOrDefault(),
                SuggestionHistory: historyDtos
            );
        }

        private static AiSuggestion? GetLatestSuggestion(Question question)
        {
            return question.AiSuggestions
                .OrderByDescending(s => s.CreatedAt)
                .ThenByDescending(s => s.Id)
                .FirstOrDefault();
        }

        private static List<int> ParseSourceIds(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return [];

            try
            {
                return JsonSerializer.Deserialize<List<int>>(json) ?? [];
            }
            catch
            {
                return [];
            }
        }
    }
}

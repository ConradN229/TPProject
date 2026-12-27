using BE_DotNet8.AI.Interfaces;
using BE_DotNet8.Data;
using BE_DotNet8.DTOs.KnowledgeBase;
using BE_DotNet8.Entities;
using BE_DotNet8.Options.Mapping;
using BE_DotNet8.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BE_DotNet8.Services
{
    public class KnowledgeBaseService : IKnowledgeBaseService
    {
        private readonly AppDbContext _db;
        private readonly IEmbeddingService _embeddingService;
        private readonly ILogger<KnowledgeBaseService> _logger;

        public KnowledgeBaseService(
        AppDbContext db,
        IEmbeddingService embeddingService,
        ILogger<KnowledgeBaseService> logger)
        {
            _db = db;
            _embeddingService = embeddingService;
            _logger = logger;
        }

        public async Task<KnowledgeArticleDto> CreateAsync(CreateKnowledgeArticleRequest request, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var article = new KnowledgeArticle
            {
                Title = request.Title.Trim(),
                Content = request.Content.Trim(),
                Tags = MappingExtensions.NormalizeTags(request.Tags),
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };

            article.EmbeddingJson = await TryBuildEmbeddingJsonAsync(article, ct);

            _db.KnowledgeArticles.Add(article);
            await _db.SaveChangesAsync(ct);

            return MappingExtensions.MapToDto(article);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var article = await _db.KnowledgeArticles.FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);

            if (article is null)
            {
                return false;
            }

            // Soft delete để giữ toàn vẹn citation của các câu hỏi cũ
            article.IsActive = false;
            article.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<IReadOnlyList<KnowledgeArticleDto>> GetAllAsync(KnowledgeQueryParams query, CancellationToken ct = default)
        {
            IQueryable<KnowledgeArticle> q = _db.KnowledgeArticles.AsNoTracking();

            if (!query.IncludeInactive)
            {
                q = q.Where(a => a.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();

                q = q.Where(a =>
                    a.Title.Contains(term) ||
                    a.Content.Contains(term) ||
                    (a.Tags != null && a.Tags.Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(query.Tag))
            {
                var tag = query.Tag.Trim().ToLowerInvariant();

                q = q.Where(a => a.Tags != null && a.Tags.ToLower().Contains(tag));
            }

            var articles = await q
                .OrderByDescending(a => a.UpdatedAt)
                .ToListAsync(ct);

            return articles.Select(MappingExtensions.MapToDto).ToList();
        }

        public async Task<KnowledgeArticleDto?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken ct = default)
        {
            IQueryable<KnowledgeArticle> q = _db.KnowledgeArticles.AsNoTracking();

            if (!includeInactive)
            {
                q = q.Where(a => a.IsActive);
            }

            var article = await q.FirstOrDefaultAsync(a => a.Id == id, ct);

            return article is null ? null : MappingExtensions.MapToDto(article);
        }

        public async Task<ReindexResultDto> ReindexEmbeddingsAsync(CancellationToken ct = default)
        {
            var articles = await _db.KnowledgeArticles.Where(a => a.IsActive).ToListAsync(ct);
            int updated = 0;
            int failed = 0;

            foreach (var article in articles)
            {
                var embeddingJson = await TryBuildEmbeddingJsonAsync(article, ct);

                if (embeddingJson is not null)
                {
                    article.EmbeddingJson = embeddingJson;
                    article.UpdatedAt = DateTime.UtcNow;
                    updated++;
                }
                else
                {
                    failed++;
                }
            }

            if (updated > 0)
            {
                await _db.SaveChangesAsync(ct);
            }

            return new ReindexResultDto(articles.Count, updated, failed);
        }

        public async Task<KnowledgeArticleDto?> UpdateAsync(int id, UpdateKnowledgeArticleRequest request, CancellationToken ct = default)
        {
            var article = await _db.KnowledgeArticles.FirstOrDefaultAsync(a => a.Id == id && a.IsActive, ct);

            if (article is null)
            {
                return null;
            }

            article.Title = request.Title.Trim();
            article.Content = request.Content.Trim();
            article.Tags = MappingExtensions.NormalizeTags(request.Tags);
            article.UpdatedAt = DateTime.UtcNow;


            // Only update the embedding if the AI ​​call is successful;
            // If the embedding API encounters a temporary error, either maintain the current state or log a warning.

            var newEmbedding = await TryBuildEmbeddingJsonAsync(article, ct);

            if (newEmbedding is not null)
            {
                article.EmbeddingJson = newEmbedding;
            }

            await _db.SaveChangesAsync(ct);
            return MappingExtensions.MapToDto(article);
        }

        private async Task<string?> TryBuildEmbeddingJsonAsync(KnowledgeArticle article, CancellationToken ct)
        {
            try
            {
                var textToEmbed = $"{article.Title}\nTags: {article.Tags ?? ""}\n{article.Content}";
                var vector = await _embeddingService.CreateEmbeddingAsync(textToEmbed, ct);

                return vector is { Length: > 0 }
                    ? JsonSerializer.Serialize(vector)
                    : null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to generate embedding for KB article {Title}", article.Title);
                return null;
            }
        }
    }
}

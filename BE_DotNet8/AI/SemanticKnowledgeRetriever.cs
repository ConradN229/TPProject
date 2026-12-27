using BE_DotNet8.AI.Interfaces;
using BE_DotNet8.AI.Models;
using BE_DotNet8.AI.SmartFaq.Api.Ai;
using BE_DotNet8.Data;
using BE_DotNet8.Options;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace BE_DotNet8.AI
{
    public class SemanticKnowledgeRetriever : IKnowledgeRetriever
    {
        private readonly AppDbContext _db;
        private readonly IEmbeddingService _embeddingService;
        private readonly KeywordKnowledgeRetriever _keywordFallback;
        private readonly AiOptions _options;
        private readonly ILogger<SemanticKnowledgeRetriever> _logger;

        public SemanticKnowledgeRetriever(
            AppDbContext db,
            IEmbeddingService embeddingService,
            KeywordKnowledgeRetriever keywordFallback,
            IOptions<AiOptions> options,
            ILogger<SemanticKnowledgeRetriever> logger)
        {
            _db = db;
            _embeddingService = embeddingService;
            _keywordFallback = keywordFallback;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<IReadOnlyList<KnowledgeMatch>> RetrieveAsync(
            string query,
            int topK = 4,
            CancellationToken ct = default)
        {
            float[]? queryVector;
            try
            {
                queryVector = await _embeddingService.CreateEmbeddingAsync(query, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Embedding failed for query; falling back to keyword search.");
                return await _keywordFallback.RetrieveAsync(query, topK, ct);
            }
            if (queryVector is not { Length: > 0 })
            {
                return await _keywordFallback.RetrieveAsync(query, topK, ct);
            }
            var articles = await _db.KnowledgeArticles
                .AsNoTracking()
                .Where(a => a.IsActive && a.EmbeddingJson != null)
                .Select(a => new { a.Id, a.Title, a.Content, a.EmbeddingJson })
                .ToListAsync(ct);
            if (articles.Count == 0)
            {
                // DB chưa có embedding (vd: mới seed xong chưa bấm reindex) → fallback keyword
                return await _keywordFallback.RetrieveAsync(query, topK, ct);
            }
            var scored = new List<KnowledgeMatch>();
            foreach (var article in articles)
            {
                var articleVector = ParseVector(article.EmbeddingJson!);
                if (articleVector is null) continue;
                var score = CosineSimilarity(queryVector, articleVector);
                if (score >= _options.MinSimilarityScore)
                {
                    scored.Add(new KnowledgeMatch(article.Id, article.Title, article.Content, score));
                }
            }
            return scored
                .OrderByDescending(m => m.Score)
                .Take(topK)
                .ToList();
        }

        private static float[]? ParseVector(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<float[]>(json);
            }
            catch
            {
                return null;
            }
        }

        private static double CosineSimilarity(float[] a, float[] b)
        {
            if (a.Length != b.Length || a.Length == 0) return 0;
            double dot = 0, normA = 0, normB = 0;
            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                normA += a[i] * a[i];
                normB += b[i] * b[i];
            }
            return (normA == 0 || normB == 0)
                ? 0
                : dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }
    }
}

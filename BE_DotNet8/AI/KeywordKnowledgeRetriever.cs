using BE_DotNet8.AI.Interfaces;
using BE_DotNet8.AI.Models;
using BE_DotNet8.Data;
using Microsoft.EntityFrameworkCore;

namespace BE_DotNet8.AI
{
    /// <summary>
    /// Retriever mặc định dùng keyword overlap — dùng làm baseline hoặc fallback khi chưa có embedding.
    /// </summary>
    public class KeywordKnowledgeRetriever : IKnowledgeRetriever
    {
        private readonly AppDbContext _db;

        private static readonly HashSet<string> StopWords =
        [
            "the", "and", "for", "how", "what", "can", "you", "with", "that", "this",
        "from", "have", "does", "are", "was", "were", "will", "not", "but",
        "là", "và", "của", "cho", "có", "thể", "làm", "sao", "như", "thế", "nào",
        "tôi", "mình", "bạn", "được", "không", "trong", "này", "khi", "thì", "với"
        ];

        public KeywordKnowledgeRetriever(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<KnowledgeMatch>> RetrieveAsync(
            string query,
            int topK = 4,
            CancellationToken ct = default)
        {
            var keywords = Tokenize(query);
            if (keywords.Count == 0)
            {
                return [];
            }

            var articles = await _db.KnowledgeArticles.AsNoTracking().Where(a => a.IsActive)
                                                      .Select(a => new { a.Id, a.Title, a.Content, a.Tags })
                                                      .ToListAsync(ct);

            var scored = articles.Select(a =>
            {
                var titleTokens = Tokenize(a.Title);
                var tagTokens = Tokenize(a.Tags ?? string.Empty);
                var contentTokens = Tokenize(a.Content);

                // Trọng số: Title (3) > Tags (2) > Content (1)
                double score = 0;
                foreach (var kw in keywords)
                {
                    if (titleTokens.Contains(kw)) score += 3;
                    if (tagTokens.Contains(kw)) score += 2;
                    if (contentTokens.Contains(kw)) score += 1;
                }

                return new KnowledgeMatch(a.Id, a.Title, a.Content, score);
            })
                .Where(m => m.Score > 0)
                .OrderByDescending(m => m.Score)
                .Take(topK)
                .ToList();


            return scored;
        }

        private static HashSet<string> Tokenize(string text)
        {
            char[] separators = [' ', '\t', '\r', '\n', ',', '.', '?', '!', ';', ':', '/', '-', '_', '(', ')', '[', ']', '"', '\''];

            return text
                .ToLowerInvariant()
                .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2 && !StopWords.Contains(t))
                .ToHashSet();
        }
    }
}

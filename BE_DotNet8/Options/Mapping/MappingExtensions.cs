using BE_DotNet8.DTOs.KnowledgeBase;
using BE_DotNet8.Entities;

namespace BE_DotNet8.Options.Mapping
{
    public class MappingExtensions
    {
        public static KnowledgeArticleDto MapToDto(KnowledgeArticle a)
        {
            var tags = string.IsNullOrWhiteSpace(a.Tags)
                ? Array.Empty<string>()
                : a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return new KnowledgeArticleDto(
                a.Id,
                a.Title,
                a.Content,
                tags,
                HasEmbedding: !string.IsNullOrWhiteSpace(a.EmbeddingJson),
                a.IsActive,
                a.CreatedAt,
                a.UpdatedAt
            );
        }

        public static string? NormalizeTags(IEnumerable<string>? tags)
        {
            if (tags is null) return null;

            var cleaned = tags
                .Select(t => t.Trim().ToLowerInvariant())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .ToList();

            return cleaned.Count == 0 ? null : string.Join(",", cleaned);
        }
    }
}

namespace BE_DotNet8.DTOs.KnowledgeBase
{
    public record KnowledgeArticleDto(
        int Id,
        string Title,
        string Content,
        IReadOnlyList<string> Tags,
        bool HasEmbedding,
        bool IsActive,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );
}

namespace BE_DotNet8.AI.Models
{
    public record KnowledgeMatch(
    int ArticleId,
    string Title,
    string Content,
    double Score
);
}

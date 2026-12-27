namespace BE_DotNet8.DTOs.KnowledgeBase
{
    public record ReindexResultDto(
        int TotalArticles,
        int UpdatedCount,
        int FailedCount
        );
}

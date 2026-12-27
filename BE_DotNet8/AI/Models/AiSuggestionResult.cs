namespace BE_DotNet8.AI.Models
{
    public record AiSuggestionResult(
    string SuggestedAnswer,
    decimal Confidence,
    IReadOnlyList<int> SourceArticleIds,
    string? Reasoning,
    string ModelUsed
);
}

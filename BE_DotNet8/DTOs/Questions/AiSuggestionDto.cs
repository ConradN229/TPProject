namespace BE_DotNet8.DTOs.Questions
{
    public record AiSuggestionDto(
    int Id,
    string SuggestedAnswer,
    decimal Confidence,
    IReadOnlyList<SourceArticleRefDto> Sources,
    string? Reasoning,
    string ModelUsed,
    string Decision,
    DateTime CreatedAt
);
}

namespace BE_DotNet8.DTOs.Questions
{
    public record QuestionDetailDto(
    int Id,
    string Title,
    string Body,
    string Status,
    string? FinalAnswer,
    string? AdminNote,
    int AskedById,
    string AskedByName,
    string? ReviewedByName,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    AiSuggestionDto? LatestSuggestion,
    IReadOnlyList<AiSuggestionDto> SuggestionHistory
);
}

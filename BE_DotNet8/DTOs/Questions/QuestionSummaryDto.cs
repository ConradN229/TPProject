namespace BE_DotNet8.DTOs.Questions
{
    public record QuestionSummaryDto(
    int Id,
    string Title,
    string Status,
    string AskedByName,
    decimal? LatestConfidence,
    DateTime CreatedAt,
    DateTime? ReviewedAt
);
}

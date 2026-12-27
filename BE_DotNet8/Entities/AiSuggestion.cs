using BE_DotNet8.Entities.Enums;

namespace BE_DotNet8.Entities
{
    public class AiSuggestion
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string SuggestedAnswer { get; set; } = string.Empty;
        public decimal Confidence { get; set; }
        public string SourceArticleIdsJson { get; set; } = "[]";
        public string? Reasoning { get; set; }
        public string ModelUsed { get; set; } = string.Empty;
        public string Decision { get; set; } = SuggestionDecisions.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Question Question { get; set; } = null!;
    }
}

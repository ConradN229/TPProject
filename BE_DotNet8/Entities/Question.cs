using BE_DotNet8.Entities.Enums;

namespace BE_DotNet8.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Status { get; set; } = QuestionConstants.Pending;
        public string? FinalAnswer { get; set; }
        public string? AdminNote { get; set; }
        public int AskedById { get; set; }
        public int? ReviewedById { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public User AskedBy { get; set; } = null!;
        public User? ReviewedBy { get; set; }
        public ICollection<AiSuggestion> AiSuggestions { get; set; } = [];
    }
}

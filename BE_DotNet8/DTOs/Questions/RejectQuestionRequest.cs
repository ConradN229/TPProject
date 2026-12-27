using System.ComponentModel.DataAnnotations;

namespace BE_DotNet8.DTOs.Questions
{
    public class RejectQuestionRequest
    {
        [Required]
        [StringLength(500, MinimumLength = 3)]
        public string Reason { get; init; } = string.Empty;
    }
}

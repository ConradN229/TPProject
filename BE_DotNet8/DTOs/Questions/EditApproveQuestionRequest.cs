using System.ComponentModel.DataAnnotations;

namespace BE_DotNet8.DTOs.Questions
{
    public class EditApproveQuestionRequest
    {
        [Required]
        [StringLength(10000, MinimumLength = 5)]
        public string FinalAnswer { get; init; } = string.Empty;

        [StringLength(500)]
        public string? AdminNote { get; init; }
    }
}

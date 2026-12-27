using System.ComponentModel.DataAnnotations;

namespace BE_DotNet8.DTOs.Questions
{
    public class CreateQuestionRequest
    {
        [Required]
        [StringLength(250, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MinLength(10)]
        public string Body { get; set; } = string.Empty;
    }
}

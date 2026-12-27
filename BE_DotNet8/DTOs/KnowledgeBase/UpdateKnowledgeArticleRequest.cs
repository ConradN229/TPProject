using System.ComponentModel.DataAnnotations;

namespace BE_DotNet8.DTOs.KnowledgeBase
{
    public class UpdateKnowledgeArticleRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MinLength(10)]
        public string Content { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = [];
    }
}

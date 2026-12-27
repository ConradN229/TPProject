namespace BE_DotNet8.DTOs.KnowledgeBase
{
    public class KnowledgeQueryParams
    {
        public string? Search { get; set; }
        public string? Tag { get; set; }
        public bool IncludeInactive { get; set; } = false;
    }
}

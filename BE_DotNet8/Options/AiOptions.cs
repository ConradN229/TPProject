namespace BE_DotNet8.Options
{
    public class AiOptions
    {
        public const string SectionName = "Ai";

        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta";
        public string ChatModel { get; set; } = "gemini-3.5-flash-lite";
        public string EmbeddingModel { get; set; } = "gemini-embedding-001";
        public double MinSimilarityScore { get; set; } = 0.45;
    }
}

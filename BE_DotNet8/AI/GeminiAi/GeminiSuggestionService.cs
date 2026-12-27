using BE_DotNet8.AI.Interfaces;
using BE_DotNet8.AI.Models;
using BE_DotNet8.Options;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text;

namespace BE_DotNet8.AI.OpenAi
{
    public class GeminiSuggestionService : IAiSuggestionService
    {
        private readonly HttpClient _http;
        private readonly AiOptions _options;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private const string SystemInstruction = """
        You are an internal FAQ assistant.
        Answer the user's question ONLY using the provided Knowledge Base articles.
        Do not invent policies, links, or steps that are not present in the articles.
        If the provided articles do not contain enough information to answer the question,
        set confidence below 0.3, return an empty sourceArticleIds array, and clearly state
        that no sufficient answer was found in the knowledge base.

        Return strictly a valid JSON object matching this schema:
        {
          "suggestedAnswer": "string",
          "confidence": 0.0,
          "sourceArticleIds": [1, 2],
          "reasoning": "1 short sentence explaining why these sources were used"
        }
        """;

        public GeminiSuggestionService(HttpClient http, IOptions<AiOptions> options)
        {
            _http = http;
            _options = options.Value;
        }

        public async Task<AiSuggestionResult> SuggestAnswerAsync(
            string questionTitle,
            string questionBody,
            IReadOnlyList<KnowledgeMatch> contextArticles,
            CancellationToken ct = default)
        {
            if (contextArticles.Count == 0)
            {
                return new AiSuggestionResult(
                    SuggestedAnswer: "No sufficient information was found in the knowledge base to answer this question.",
                    Confidence: 0.15m,
                    SourceArticleIds: [],
                    Reasoning: "No relevant knowledge base articles were matched.",
                    ModelUsed: _options.ChatModel
                );
            }

            var userPrompt = BuildUserPrompt(questionTitle, questionBody, contextArticles);
            var url = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.ChatModel}:generateContent";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("x-goog-api-key", _options.ApiKey);
            request.Content = JsonContent.Create(new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = SystemInstruction } }
                },
                contents = new[]
                {
                new
                {
                    parts = new[] { new { text = userPrompt } }
                }
            },
                generationConfig = new
                {
                    temperature = 0.2,
                    responseMimeType = "application/json"
                }
            });

            using var response = await _http.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var rawText = ExtractCandidateText(doc.RootElement);
            var parsed = ParseStructuredResponse(rawText);

            return new AiSuggestionResult(
                SuggestedAnswer: parsed.SuggestedAnswer ?? "Unable to generate a suggested answer.",
                Confidence: Math.Clamp(parsed.Confidence, 0m, 1m),
                SourceArticleIds: parsed.SourceArticleIds ?? [],
                Reasoning: parsed.Reasoning,
                ModelUsed: _options.ChatModel
            );
        }

        private static string BuildUserPrompt(
            string questionTitle,
            string questionBody,
            IReadOnlyList<KnowledgeMatch> contextArticles)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Question Title: {questionTitle}");
            sb.AppendLine($"Question Details: {questionBody}");
            sb.AppendLine();
            sb.AppendLine("Knowledge Base Articles:");

            foreach (var article in contextArticles)
            {
                sb.AppendLine($"[ID: {article.ArticleId}] Title: {article.Title}");
                sb.AppendLine($"Content: {article.Content}");
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private static string ExtractCandidateText(JsonElement root)
        {
            var candidates = root.GetProperty("candidates");
            var first = candidates[0];
            var parts = first.GetProperty("content").GetProperty("parts");
            return parts[0].GetProperty("text").GetString()
                ?? throw new InvalidOperationException("Gemini returned an empty response.");
        }

        private static GeminiJsonPayload ParseStructuredResponse(string rawText)
        {
            var cleaned = rawText.Trim();

            // Phòng hờ trường hợp model vẫn bọc ```json ... ```
            if (cleaned.StartsWith("```"))
            {
                var firstNewLine = cleaned.IndexOf('\n');
                var lastFence = cleaned.LastIndexOf("```", StringComparison.Ordinal);
                if (firstNewLine >= 0 && lastFence > firstNewLine)
                {
                    cleaned = cleaned[(firstNewLine + 1)..lastFence].Trim();
                }
            }

            return JsonSerializer.Deserialize<GeminiJsonPayload>(cleaned, JsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize Gemini JSON payload.");
        }

        private sealed class GeminiJsonPayload
        {
            [JsonPropertyName("suggestedAnswer")]
            public string? SuggestedAnswer { get; set; }

            [JsonPropertyName("confidence")]
            public decimal Confidence { get; set; }

            [JsonPropertyName("sourceArticleIds")]
            public List<int>? SourceArticleIds { get; set; }

            [JsonPropertyName("reasoning")]
            public string? Reasoning { get; set; }
        }
    }
}

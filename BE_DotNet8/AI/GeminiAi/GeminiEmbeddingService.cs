using BE_DotNet8.AI.Interfaces;
using BE_DotNet8.Options;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace BE_DotNet8.AI.OpenAi
{
    public class GeminiEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _http;
        private readonly AiOptions _options;

        public GeminiEmbeddingService(HttpClient http, IOptions<AiOptions> options)
        {
            _http = http;
            _options = options.Value;
        }

        public async Task<float[]?> CreateEmbeddingAsync(string text, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_options.ApiKey) || string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            var url = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.EmbeddingModel}:embedContent";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            // Truyền key qua header để không bị lộ trong log URL
            request.Headers.Add("x-goog-api-key", _options.ApiKey);
            request.Content = JsonContent.Create(new
            {
                content = new
                {
                    parts = new[] { new { text } }
                }
            });

            using var response = await _http.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            if (!doc.RootElement.TryGetProperty("embedding", out var embeddingEl) ||
                !embeddingEl.TryGetProperty("values", out var valuesEl))
            {
                return null;
            }

            return valuesEl.EnumerateArray().Select(v => v.GetSingle()).ToArray();
        }
    }
}

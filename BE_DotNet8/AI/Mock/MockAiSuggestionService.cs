namespace BE_DotNet8.AI.Mock;

using BE_DotNet8.AI.Interfaces;
using BE_DotNet8.AI.Models;

public class MockAiSuggestionService : IAiSuggestionService
{
    public Task<AiSuggestionResult> SuggestAnswerAsync(
        string questionTitle,
        string questionBody,
        IReadOnlyList<KnowledgeMatch> contextArticles,
        CancellationToken ct = default)
    {
        if (contextArticles.Count == 0)
        {
            return Task.FromResult(new AiSuggestionResult(
                SuggestedAnswer: "No sufficient information was found in the knowledge base to answer this question. Please review manually.",
                Confidence: 0.20m,
                SourceArticleIds: [],
                Reasoning: "No matching knowledge base articles were retrieved.",
                ModelUsed: "mock-fallback"
            ));
        }

        var top = contextArticles[0];
        var preview = top.Content.Length > 300
            ? top.Content[..300] + "..."
            : top.Content;

        var confidence = contextArticles.Count >= 2 ? 0.82m : 0.68m;

        var result = new AiSuggestionResult(
            SuggestedAnswer: $"Based on \"{top.Title}\": {preview}",
            Confidence: confidence,
            SourceArticleIds: contextArticles.Take(2).Select(a => a.ArticleId).ToList(),
            Reasoning: $"Matched {contextArticles.Count} relevant knowledge base article(s) (mock fallback mode).",
            ModelUsed: "mock-fallback"
        );

        return Task.FromResult(result);
    }
}

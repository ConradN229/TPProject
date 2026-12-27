using BE_DotNet8.AI.Models;

namespace BE_DotNet8.AI.Interfaces
{
    public interface IAiSuggestionService
    {
        Task<AiSuggestionResult> SuggestAnswerAsync(
            string questionTitle,
            string questionBody,
            IReadOnlyList<KnowledgeMatch> contextArticles,
            CancellationToken ct = default);
    }
}

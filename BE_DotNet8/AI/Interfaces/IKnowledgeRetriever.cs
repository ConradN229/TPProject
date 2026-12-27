using BE_DotNet8.AI.Models;

namespace BE_DotNet8.AI.Interfaces
{
    public interface IKnowledgeRetriever
    {
        Task<IReadOnlyList<KnowledgeMatch>> RetrieveAsync(
            string query,
            int topK = 4,
            CancellationToken ct = default);
    }
}

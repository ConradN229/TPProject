using BE_DotNet8.DTOs.KnowledgeBase;

namespace BE_DotNet8.Services.Interfaces
{
    public interface IKnowledgeBaseService
    {
        Task<IReadOnlyList<KnowledgeArticleDto>> GetAllAsync(KnowledgeQueryParams query, CancellationToken ct = default);

        Task<KnowledgeArticleDto?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken ct = default);

        Task<KnowledgeArticleDto> CreateAsync(CreateKnowledgeArticleRequest request, CancellationToken ct = default);

        Task<KnowledgeArticleDto?> UpdateAsync(int id, UpdateKnowledgeArticleRequest request, CancellationToken ct = default);

        Task<bool> DeleteAsync(int id, CancellationToken ct = default);

        Task<ReindexResultDto> ReindexEmbeddingsAsync(CancellationToken ct = default);
    }
}

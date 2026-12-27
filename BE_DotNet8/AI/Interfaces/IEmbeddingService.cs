namespace BE_DotNet8.AI.Interfaces
{
    public interface IEmbeddingService
    {
        /// <summary>
        /// Return null if not configuring AI provider (fallback mode).
        /// </summary>
        Task<float[]?> CreateEmbeddingAsync(string text, CancellationToken ct = default);
    }
}

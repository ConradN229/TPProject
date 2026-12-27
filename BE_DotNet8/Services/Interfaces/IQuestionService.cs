using BE_DotNet8.DTOs.Questions;

namespace BE_DotNet8.Services.Interfaces
{
    public interface IQuestionService
    {
        Task<IReadOnlyList<QuestionSummaryDto>> GetAllAsync(
            QuestionQueryParams query,
            int currentUserId,
            bool isAdmin,
            CancellationToken ct = default);

        Task<ServiceResult<QuestionDetailDto>> GetByIdAsync(
            int id,
            int currentUserId,
            bool isAdmin,
            CancellationToken ct = default);

        Task<QuestionDetailDto> SubmitAsync(
            CreateQuestionRequest request,
            int userId,
            CancellationToken ct = default);

        Task<ServiceResult<QuestionDetailDto>> ApproveAsync(
            int id,
            int adminId,
            CancellationToken ct = default);

        Task<ServiceResult<QuestionDetailDto>> EditApproveAsync(
            int id,
            EditApproveQuestionRequest request,
            int adminId,
            CancellationToken ct = default);

        Task<ServiceResult<QuestionDetailDto>> RejectAsync(
            int id,
            RejectQuestionRequest request,
            int adminId,
            CancellationToken ct = default);

        Task<ServiceResult<QuestionDetailDto>> RegenerateSuggestionAsync(
            int id,
            CancellationToken ct = default);
    }
}

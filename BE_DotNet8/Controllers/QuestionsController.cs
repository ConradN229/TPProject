using BE_DotNet8.DTOs.Questions;
using BE_DotNet8.Entities.Enums;
using BE_DotNet8.Services;
using BE_DotNet8.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BE_DotNet8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }


        /// <summary>
        /// Lấy danh sách câu hỏi (User xem của mình, Admin xem tất cả). Hỗ trợ ?status=&search=.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<QuestionSummaryDto>>> GetAll(
            [FromQuery] QuestionQueryParams query,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var isAdmin = User.IsInRole("Admin");

            var items = await _questionService.GetAllAsync(query, userId, isAdmin, ct);
            return Ok(items);
        }

        /// <summary>
        /// Xem chi tiết câu hỏi + gợi ý AI mới nhất + lịch sử gợi ý + nguồn KB trích dẫn.
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<QuestionDetailDto>> GetById(int id, CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var isAdmin = User.IsInRole("Admin");

            var result = await _questionService.GetByIdAsync(id, userId, isAdmin, ct);
            return ToActionResult(result);
        }

        /// <summary>
        /// Submit câu hỏi mới → tự động chạy RAG pipeline tạo AI suggestion.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<QuestionDetailDto>> Submit(
            [FromBody] CreateQuestionRequest request,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var created = await _questionService.SubmitAsync(request, userId, ct);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Admin duyệt nguyên văn gợi ý mới nhất của AI.
        /// </summary>
        [HttpPost("{id:int}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<QuestionDetailDto>> Approve(int id, CancellationToken ct)
        {
            var adminId = GetCurrentUserId();
            var result = await _questionService.ApproveAsync(id, adminId, ct);

            return ToActionResult(result);
        }

        /// <summary>
        /// Admin chỉnh sửa và duyệt (hoạt động cả khi AI lỗi và câu hỏi ở NeedsManualReview).
        /// </summary>
        [HttpPost("{id:int}/edit-approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<QuestionDetailDto>> EditApprove(
            int id,
            [FromBody] EditApproveQuestionRequest request,
            CancellationToken ct)
        {
            var adminId = GetCurrentUserId();
            var result = await _questionService.EditApproveAsync(id, request, adminId, ct);

            return ToActionResult(result);
        }

        /// <summary>
        /// Admin từ chối câu hỏi kèm lý do.
        /// </summary>
        [HttpPost("{id:int}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<QuestionDetailDto>> Reject(
            int id,
            [FromBody] RejectQuestionRequest request,
            CancellationToken ct)
        {
            var adminId = GetCurrentUserId();
            var result = await _questionService.RejectAsync(id, request, adminId, ct);

            return ToActionResult(result);
        }

        /// <summary>
        /// Admin yêu cầu AI sinh lại gợi ý (vd: sau khi mới cập nhật Knowledge Base).
        /// </summary>
        [HttpPost("{id:int}/regenerate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<QuestionDetailDto>> Regenerate(int id, CancellationToken ct)
        {
            var result = await _questionService.RegenerateSuggestionAsync(id, ct);
            return ToActionResult(result);
        }

        private int GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.FindFirstValue("sub");

            if (!int.TryParse(raw, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user identifier claim.");
            }

            return userId;
        }

        private ActionResult<T> ToActionResult<T>(ServiceResult<T> result) => result.Status switch
        {
            ServiceStatus.Ok => Ok(result.Data),
            ServiceStatus.NotFound => NotFound(new { message = result.Error }),
            ServiceStatus.Forbidden => Forbid(),
            ServiceStatus.Conflict => Conflict(new { message = result.Error }),
            ServiceStatus.Invalid => BadRequest(new { message = result.Error }),
            _ => StatusCode(500)
        };
    }
}

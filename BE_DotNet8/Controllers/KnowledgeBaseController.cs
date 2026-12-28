using BE_DotNet8.DTOs.KnowledgeBase;
using BE_DotNet8.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BE_DotNet8.Controllers
{
    [Route("api/kb")]
    [ApiController]
    [Authorize]
    public class KnowledgeBaseController : ControllerBase
    {
        private readonly IKnowledgeBaseService _kbService;

        public KnowledgeBaseController(IKnowledgeBaseService kbService)
        {
            _kbService = kbService;
        }

        /// <summary>
        /// Get list of KB articles (User/Admin). Support ?search=, ?tag=, ?includeInactive=true (Admin only).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<KnowledgeArticleDto>>> GetAll([FromQuery] KnowledgeQueryParams query, CancellationToken ct)
        {
            // Do not accept user for soft-deleted article
            if (query.IncludeInactive && !User.IsInRole("Admin"))
            {
                query.IncludeInactive = false;
            }

            var items = await _kbService.GetAllAsync(query, ct);
            return Ok(items);
        }

        /// <summary>
        /// Detail of the KB article.
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<KnowledgeArticleDto>> GetById(int id, CancellationToken ct)
        {
            var isAdmin = User.IsInRole("Admin");
            var article = await _kbService.GetByIdAsync(id, includeInactive: isAdmin, ct);

            return article is null ? NotFound() : Ok(article);
        }

        // POST /api/kb
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateArticle([FromBody] CreateKnowledgeArticleRequest request, CancellationToken ct)
        {
            var created = await _kbService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/kb/{id}
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArticle(int id, [FromBody] UpdateKnowledgeArticleRequest request, CancellationToken ct)
        {
            var updated = await _kbService.UpdateAsync(id, request, ct);
            return updated is null ? NotFound() : Ok(updated);
        }

        // DELETE /api/kb/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticle(int id, CancellationToken ct)
        {
            var deleted = await _kbService.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }

        /// <summary>
        /// Sinh lại embedding cho toàn bộ bài KB active (hữu ích sau khi seed hoặc đổi model).
        /// </summary>
        [HttpPost("reindex")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ReindexResultDto>> Reindex(CancellationToken ct)
        {
            var result = await _kbService.ReindexEmbeddingsAsync(ct);
            return Ok(result);
        }
    }
}

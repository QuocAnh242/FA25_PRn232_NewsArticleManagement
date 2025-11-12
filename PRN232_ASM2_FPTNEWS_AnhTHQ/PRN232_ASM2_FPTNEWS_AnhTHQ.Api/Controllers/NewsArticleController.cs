using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.ErrorReponse;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Api.Controllers
{
    [Route("api/news-articles")]
    [ApiController]
    [Authorize]
    public class NewsArticleController : ControllerBase
    {
        private readonly INewsArticleService _newsArticleService;

        public NewsArticleController(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<NewsArticleDto>>>> GetAllNewsArticles()
        {
            try
            {
                var articleDtos = await _newsArticleService.GetAllNewsArticlesAsync();
                return Ok(ApiResponse<List<NewsArticleDto>>.Success(articleDtos, "News articles retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<NewsArticleDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<NewsArticleDto>>> GetNewsArticleById(int id)
        {
            try
            {
                var articleDto = await _newsArticleService.GetNewsArticleByIdAsync(id);
                if (articleDto == null)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40401);
                    return NotFound(ApiResponse<NewsArticleDto>.Error(error.Message, error.StatusCode));
                }

                return Ok(ApiResponse<NewsArticleDto>.Success(articleDto, "News article retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<NewsArticleDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<ApiResponse<List<NewsArticleDto>>>> GetNewsArticlesByCategory(int categoryId)
        {
            try
            {
                var articleDtos = await _newsArticleService.GetNewsArticlesByCategoryAsync(categoryId);
                return Ok(ApiResponse<List<NewsArticleDto>>.Success(articleDtos, "News articles retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<NewsArticleDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<ApiResponse<List<NewsArticleDto>>>> GetNewsArticlesByStatus(string status)
        {
            try
            {
                var articleDtos = await _newsArticleService.GetNewsArticlesByStatusAsync(status);
                return Ok(ApiResponse<List<NewsArticleDto>>.Success(articleDtos, "News articles retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<NewsArticleDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("author/{authorId}")]
        public async Task<ActionResult<ApiResponse<List<NewsArticleDto>>>> GetNewsArticlesByAuthor(int authorId)
        {
            try
            {
                var articleDtos = await _newsArticleService.GetNewsArticlesByAuthorAsync(authorId);
                return Ok(ApiResponse<List<NewsArticleDto>>.Success(articleDtos, "News articles retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<NewsArticleDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<ApiResponse<List<NewsArticleDto>>>> SearchNewsArticles([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<List<NewsArticleDto>>.Error("Search term is required", error.StatusCode));
                }

                var articleDtos = await _newsArticleService.SearchNewsArticlesAsync(searchTerm);
                return Ok(ApiResponse<List<NewsArticleDto>>.Success(articleDtos, "Search results retrieved successfully"));
            }
            catch (ArgumentException ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                return BadRequest(ApiResponse<List<NewsArticleDto>>.Error(ex.Message, error.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<NewsArticleDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("paginated")]
        public async Task<ActionResult<ApiResponse<object>>> GetNewsArticlesPaginated(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null,
            [FromQuery] int? categoryId = null)
        {
            try
            {
                var (articleDtos, totalCount, pageNum, pageSz, totalPages) = await _newsArticleService.GetNewsArticlesPaginatedAsync(pageNumber, pageSize, status, categoryId);

                var response = new
                {
                    Articles = articleDtos,
                    TotalCount = totalCount,
                    PageNumber = pageNum,
                    PageSize = pageSz,
                    TotalPages = totalPages
                };

                return Ok(ApiResponse<object>.Success(response, "News articles retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("recent")]
        public async Task<ActionResult<ApiResponse<List<NewsArticleDto>>>> GetRecentNewsArticles([FromQuery] int count = 10)
        {
            try
            {
                var articleDtos = await _newsArticleService.GetRecentNewsArticlesAsync(count);
                return Ok(ApiResponse<List<NewsArticleDto>>.Success(articleDtos, "Recent news articles retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<NewsArticleDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPost]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<NewsArticleDto>>> CreateNewsArticle([FromBody] CreateNewsArticle request)
        {
            try
            {
                // Get current user ID from JWT token (always override with token value)
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null)
                {
                    // Parse userId from token (can be "0" for admin)
                    if (int.TryParse(userIdClaim.Value, out var currentUserId))
                    {
                        request.CreatedById = currentUserId;
                    }
                }

                // Validate CreatedById (allow 0 for admin account)
                if (request.CreatedById < 0)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<NewsArticleDto>.Error("Invalid user ID", error.StatusCode));
                }

                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<NewsArticleDto>.Error(error.Message, error.StatusCode));
                }

                var articleDto = await _newsArticleService.CreateNewsArticleAsync(request);
                return CreatedAtAction(nameof(GetNewsArticleById), new { id = articleDto.NewsArticleId },
                    ApiResponse<NewsArticleDto>.Success(articleDto, "News article created successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40402);
                    return NotFound(ApiResponse<NewsArticleDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error2.StatusCode, ApiResponse<NewsArticleDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<NewsArticleDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<NewsArticleDto>>> UpdateNewsArticle(int id, [FromBody] UpdateNewsArticle request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<NewsArticleDto>.Error(error.Message, error.StatusCode));
                }

                var articleDto = await _newsArticleService.UpdateNewsArticleAsync(id, request);
                return Ok(ApiResponse<NewsArticleDto>.Success(articleDto, "News article updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40401);
                    return NotFound(ApiResponse<NewsArticleDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error2.StatusCode, ApiResponse<NewsArticleDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<NewsArticleDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteNewsArticle(int id)
        {
            try
            {
                var result = await _newsArticleService.DeleteNewsArticleAsync(id);
                if (result)
                {
                    return Ok(ApiResponse<object>.Success("News article deleted successfully"));
                }

                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error("Failed to delete news article", error.StatusCode));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40401);
                    return NotFound(ApiResponse<object>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error2.StatusCode, ApiResponse<object>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error(error.Message, error.StatusCode));
            }
        }
    }
}


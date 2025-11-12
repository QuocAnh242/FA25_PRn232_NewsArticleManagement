using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.ErrorReponse;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Api.Controllers
{
    [Route("api/categories")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAllCategories()
        {
            try
            {
                var categoryDtos = await _categoryService.GetAllCategoriesAsync();
                return Ok(ApiResponse<List<CategoryDto>>.Success(categoryDtos, "Categories retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<CategoryDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetActiveCategories()
        {
            try
            {
                var categoryDtos = await _categoryService.GetActiveCategoriesAsync();
                return Ok(ApiResponse<List<CategoryDto>>.Success(categoryDtos, "Active categories retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<CategoryDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetCategoryById(int id)
        {
            try
            {
                var categoryDto = await _categoryService.GetCategoryByIdAsync(id);
                if (categoryDto == null)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40402);
                    return NotFound(ApiResponse<CategoryDto>.Error(error.Message, error.StatusCode));
                }

                return Ok(ApiResponse<CategoryDto>.Success(categoryDto, "Category retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<CategoryDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPost]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory([FromBody] CreateCategory request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<CategoryDto>.Error(error.Message, error.StatusCode));
                }

                var categoryDto = await _categoryService.CreateCategoryAsync(request);
                return CreatedAtAction(nameof(GetCategoryById), new { id = categoryDto.CategoryId },
                    ApiResponse<CategoryDto>.Success(categoryDto, "Category created successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("already exists"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40901);
                    return Conflict(ApiResponse<CategoryDto>.Error(ex.Message, error.StatusCode));
                }
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40402);
                    return NotFound(ApiResponse<CategoryDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB40002);
                return BadRequest(ApiResponse<CategoryDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<CategoryDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(int id, [FromBody] UpdateCategory request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<CategoryDto>.Error(error.Message, error.StatusCode));
                }

                var categoryDto = await _categoryService.UpdateCategoryAsync(id, request);
                return Ok(ApiResponse<CategoryDto>.Success(categoryDto, "Category updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40402);
                    return NotFound(ApiResponse<CategoryDto>.Error(ex.Message, error.StatusCode));
                }
                if (ex.Message.Contains("already exists"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40901);
                    return Conflict(ApiResponse<CategoryDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB40002);
                return BadRequest(ApiResponse<CategoryDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<CategoryDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteCategory(int id)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id);
                if (result)
                {
                    return Ok(ApiResponse<object>.Success("Category deleted successfully"));
                }

                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error("Failed to delete category", error.StatusCode));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40402);
                    return NotFound(ApiResponse<object>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB40002);
                return BadRequest(ApiResponse<object>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error(error.Message, error.StatusCode));
            }
        }
    }
}


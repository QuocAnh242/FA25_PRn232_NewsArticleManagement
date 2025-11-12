using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllCategoriesAsync();
        Task<List<CategoryDto>> GetActiveCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategory request);
        Task<CategoryDto> UpdateCategoryAsync(int id, UpdateCategory request);
        Task<bool> DeleteCategoryAsync(int id);
    }
}


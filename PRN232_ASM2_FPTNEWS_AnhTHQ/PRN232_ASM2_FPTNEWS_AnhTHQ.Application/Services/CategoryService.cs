using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepos _categoryRepos;

        public CategoryService(ICategoryRepos categoryRepos)
        {
            _categoryRepos = categoryRepos;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepos.GetAllCategoriesAsync();
            return categories.Select(MapToDto).ToList();
        }

        public async Task<List<CategoryDto>> GetActiveCategoriesAsync()
        {
            var categories = await _categoryRepos.GetActiveCategoriesAsync();
            return categories.Select(MapToDto).ToList();
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepos.GetCategoryByIdAsync(id);
            return category != null ? MapToDto(category) : null;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategory request)
        {
            // Check if category name already exists
            if (await _categoryRepos.CategoryNameExistsAsync(request.CategoryName))
            {
                throw new InvalidOperationException("Category name already exists");
            }

            // Validate parent category if provided
            if (request.ParentCategoryId.HasValue)
            {
                if (!await _categoryRepos.ParentCategoryExistsAsync(request.ParentCategoryId.Value))
                {
                    throw new InvalidOperationException("Parent category not found");
                }
            }

            var category = new Category
            {
                CategoryName = request.CategoryName,
                CategoryDescription = request.CategoryDescription,
                ParentCategoryId = request.ParentCategoryId,
                IsActive = request.IsActive
            };

            await _categoryRepos.CreateCategoryAsync(category);
            return MapToDto(category);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, UpdateCategory request)
        {
            var category = await _categoryRepos.GetCategoryByIdAsync(id);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found");
            }

            // Check if category name already exists (excluding current category)
            if (!string.IsNullOrEmpty(request.CategoryName) && 
                await _categoryRepos.CategoryNameExistsAsync(request.CategoryName, id))
            {
                throw new InvalidOperationException("Category name already exists");
            }

            // Validate parent category if provided
            if (request.ParentCategoryId.HasValue)
            {
                if (request.ParentCategoryId.Value == id)
                {
                    throw new InvalidOperationException("Category cannot be its own parent");
                }

                if (!await _categoryRepos.ParentCategoryExistsAsync(request.ParentCategoryId.Value))
                {
                    throw new InvalidOperationException("Parent category not found");
                }
            }

            // Update properties
            if (!string.IsNullOrEmpty(request.CategoryName))
                category.CategoryName = request.CategoryName;
            if (request.CategoryDescription != null)
                category.CategoryDescription = request.CategoryDescription;
            if (request.ParentCategoryId.HasValue)
                category.ParentCategoryId = request.ParentCategoryId;
            if (request.IsActive.HasValue)
                category.IsActive = request.IsActive.Value;

            await _categoryRepos.UpdateCategoryAsync(category);
            return MapToDto(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _categoryRepos.GetCategoryByIdAsync(id);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found");
            }

            // Check if category has child categories
            if (await _categoryRepos.HasChildCategoriesAsync(id))
            {
                throw new InvalidOperationException("Cannot delete category with child categories");
            }

            return await _categoryRepos.DeleteCategoryAsync(category);
        }

        private CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription,
                ParentCategoryId = category.ParentCategoryId,
                ParentCategoryName = category.ParentCategory?.CategoryName,
                IsActive = category.IsActive,
                ChildCategoryCount = category.InverseParentCategory?.Count ?? 0
            };
        }
    }
}


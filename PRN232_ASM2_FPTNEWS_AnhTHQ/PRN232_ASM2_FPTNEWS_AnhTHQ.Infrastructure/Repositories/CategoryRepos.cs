using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.Repositories
{
    public class CategoryRepos : ICategoryRepos
    {
        private readonly CategoryDAO _categoryDAO;

        public CategoryRepos(CategoryDAO categoryDAO)
        {
            _categoryDAO = categoryDAO;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _categoryDAO.GetAllWithParentAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _categoryDAO.GetByIdWithRelationsAsync(id);
        }

        public async Task CreateCategoryAsync(Category category)
        {
            await _categoryDAO.CreateAsync(category);
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            await _categoryDAO.UpdateAsync(category);
        }

        public async Task<bool> DeleteCategoryAsync(Category category)
        {
            return await _categoryDAO.RemoveAsync(category);
        }

        public async Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeId = null)
        {
            return await _categoryDAO.CategoryNameExistsAsync(categoryName, excludeId);
        }

        public async Task<bool> ParentCategoryExistsAsync(int parentId)
        {
            return await _categoryDAO.ParentCategoryExistsAsync(parentId);
        }

        public async Task<bool> HasChildCategoriesAsync(int categoryId)
        {
            return await _categoryDAO.HasChildCategoriesAsync(categoryId);
        }

        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await _categoryDAO.GetActiveCategoriesAsync();
        }
    }
}

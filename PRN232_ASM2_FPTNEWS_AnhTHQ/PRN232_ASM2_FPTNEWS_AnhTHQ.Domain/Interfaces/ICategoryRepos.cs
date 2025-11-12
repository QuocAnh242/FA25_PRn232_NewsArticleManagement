using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces
{
    public interface ICategoryRepos
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(Category category);
        Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeId = null);
        Task<bool> ParentCategoryExistsAsync(int parentId);
        Task<bool> HasChildCategoriesAsync(int categoryId);
        Task<List<Category>> GetActiveCategoriesAsync();
    }
}

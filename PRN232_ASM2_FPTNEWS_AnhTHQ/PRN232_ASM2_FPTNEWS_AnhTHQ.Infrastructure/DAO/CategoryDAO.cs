using Microsoft.EntityFrameworkCore;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.DAO
{
    public class CategoryDAO
    {
        private readonly FPTNewsContext _context;

        public CategoryDAO(FPTNewsContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(Category category)
        {
            _context.Categories.Attach(category);
            _context.Entry(category).State = EntityState.Modified;
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> RemoveAsync(Category category)
        {
            if (_context.Entry(category).State == EntityState.Detached)
            {
                _context.Categories.Attach(category);
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Category>> GetAllWithParentAsync()
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .ToListAsync();
        }
        public async Task<Category?> GetByIdWithRelationsAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.InverseParentCategory)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category != null)
            {
                _context.Entry(category).State = EntityState.Detached;
            }

            return category;
        }
        public async Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeId = null)
        {
            var query = _context.Categories
                .Where(c => c.CategoryName.ToLower() == categoryName.ToLower());

            if (excludeId.HasValue)
            {
                query = query.Where(c => c.CategoryId != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<List<Category>> GetChildCategoriesAsync(int parentId)
        {
            return await _context.Categories
                .Where(c => c.ParentCategoryId == parentId)
                .ToListAsync();
        }
        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await _context.Categories
                .Include(c => c.ParentCategory)
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<bool> HasChildCategoriesAsync(int categoryId)
        {
            return await _context.Categories
                .AnyAsync(c => c.ParentCategoryId == categoryId);
        }

        public async Task<bool> ParentCategoryExistsAsync(int parentId)
        {
            return await _context.Categories
                .AnyAsync(c => c.CategoryId == parentId);
        }
    }
}

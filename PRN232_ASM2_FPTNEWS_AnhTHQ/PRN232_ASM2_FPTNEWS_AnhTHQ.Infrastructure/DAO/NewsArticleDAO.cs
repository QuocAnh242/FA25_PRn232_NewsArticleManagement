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
    public class NewsArticleDAO
    {
        private readonly FPTNewsContext _context;

        public NewsArticleDAO(FPTNewsContext context)
        {
            _context = context;
        }

        public async Task<int> CreateNewsArticleAsync(NewsArticle newsArticle, List<int>? tagIds = null)
        {
            // Add tags if provided
            if (tagIds != null && tagIds.Any())
            {
                var tags = await _context.Tags
                    .Where(t => tagIds.Contains(t.TagId))
                    .ToListAsync();
                newsArticle.Tags = tags;
            }

            _context.NewsArticles.Add(newsArticle);
            return await _context.SaveChangesAsync();
        }
        public async Task<int> UpdateNewsArticleAsync(NewsArticle newsArticle, List<int>? tagIds = null)
        {
            // Attach the entity
            _context.NewsArticles.Attach(newsArticle);
            _context.Entry(newsArticle).State = EntityState.Modified;

            // Update tags if provided
            if (tagIds != null)
            {
                // Load existing tags
                await _context.Entry(newsArticle)
                    .Collection(n => n.Tags)
                    .LoadAsync();

                // Clear existing tags
                newsArticle.Tags.Clear();

                // Add new tags
                var tags = await _context.Tags
                    .Where(t => tagIds.Contains(t.TagId))
                    .ToListAsync();

                foreach (var tag in tags)
                {
                    newsArticle.Tags.Add(tag);
                }
            }

            return await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteNewsArticleAsync(NewsArticle newsArticle)
        {
            if (_context.Entry(newsArticle).State == EntityState.Detached)
            {
                _context.NewsArticles.Attach(newsArticle);
            }

            _context.NewsArticles.Remove(newsArticle);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<NewsArticle?> GetNewsArticleByIdAsync(int id)
        {
            var entity = await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .FirstOrDefaultAsync(n => n.NewsArticleId == id);

            if (entity != null)
            {
                _context.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }
        public async Task<List<NewsArticle>> GetAllNewsArticlesAsync()
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.IsActive)
                .ToListAsync();
        }
        public async Task<List<NewsArticle>> GetNewsArticlesByCategoryAsync(int categoryId)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.CategoryId == categoryId)
                .ToListAsync();
        }
        public async Task<List<NewsArticle>> GetNewsArticlesByStatusAsync(string status)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.NewsStatus == status)
                .ToListAsync();
        }
        public async Task<List<NewsArticle>> GetNewsArticlesByAuthorAsync(int authorId)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.CreatedById == authorId)
                .ToListAsync();
        }
        public async Task<List<NewsArticle>> GetNewsArticlesByTagAsync(int tagId)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.Tags.Any(t => t.TagId == tagId))
                .ToListAsync();
        }
        public async Task<List<NewsArticle>> SearchNewsArticlesAsync(string searchTerm)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.NewsTitle.Contains(searchTerm) ||
                           n.NewsContent.Contains(searchTerm) ||
                           (n.Headline != null && n.Headline.Contains(searchTerm)))
                .ToListAsync();
        }
        public async Task<(List<NewsArticle> articles, int totalCount)> GetNewsArticlesPaginatedAsync(
            int pageNumber,
            int pageSize,
            string? status = null,
            int? categoryId = null)
        {
            var query = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(n => n.NewsStatus == status);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(n => n.CategoryId == categoryId.Value);
            }

            // Get total count
            var totalCount = await query.CountAsync();

            // Get paginated results
            var articles = await query
                .OrderByDescending(n => n.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (articles, totalCount);
        }
        public async Task<List<NewsArticle>> GetRecentNewsArticlesAsync(int count = 10)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.Tags)
                .Where(n => n.NewsStatus == "Published")
                .OrderByDescending(n => n.CreatedDate)
                .Take(count)
                .ToListAsync();
        }
        public async Task<bool> NewsArticleExistsAsync(int id)
        {
            return await _context.NewsArticles.AnyAsync(n => n.NewsArticleId == id);
        }
        public async Task<Dictionary<string, int>> GetNewsArticleCountByStatusAsync()
        {
            return await _context.NewsArticles
                .GroupBy(n => n.NewsStatus)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }
    }
}

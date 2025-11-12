using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces;
using System.Linq;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepos _newsArticleRepos;
        private readonly ICategoryRepos _categoryRepos;
        private readonly IUserRepos _userRepos;

        public NewsArticleService(INewsArticleRepos newsArticleRepos, ICategoryRepos categoryRepos, IUserRepos userRepos)
        {
            _newsArticleRepos = newsArticleRepos;
            _categoryRepos = categoryRepos;
            _userRepos = userRepos;
        }

        public async Task<List<NewsArticleDto>> GetAllNewsArticlesAsync()
        {
            var articles = await _newsArticleRepos.GetAllNewsArticlesAsync();
            return articles.Select(MapToDto).ToList();
        }

        public async Task<NewsArticleDto?> GetNewsArticleByIdAsync(int id)
        {
            var article = await _newsArticleRepos.GetNewsArticleByIdAsync(id);
            return article != null ? MapToDto(article) : null;
        }

        public async Task<List<NewsArticleDto>> GetNewsArticlesByCategoryAsync(int categoryId)
        {
            var articles = await _newsArticleRepos.GetNewsArticlesByCategoryAsync(categoryId);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<List<NewsArticleDto>> GetNewsArticlesByStatusAsync(string status)
        {
            var articles = await _newsArticleRepos.GetNewsArticlesByStatusAsync(status);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<List<NewsArticleDto>> GetNewsArticlesByAuthorAsync(int authorId)
        {
            var articles = await _newsArticleRepos.GetNewsArticlesByAuthorAsync(authorId);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<List<NewsArticleDto>> SearchNewsArticlesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                throw new ArgumentException("Search term is required", nameof(searchTerm));
            }

            var articles = await _newsArticleRepos.SearchNewsArticlesAsync(searchTerm);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<(List<NewsArticleDto> articles, int totalCount, int pageNumber, int pageSize, int totalPages)> GetNewsArticlesPaginatedAsync(
            int pageNumber, int pageSize, string? status = null, int? categoryId = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var (articles, totalCount) = await _newsArticleRepos.GetNewsArticlesPaginatedAsync(pageNumber, pageSize, status, categoryId);
            var articleDtos = articles.Select(MapToDto).ToList();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return (articleDtos, totalCount, pageNumber, pageSize, totalPages);
        }

        public async Task<List<NewsArticleDto>> GetRecentNewsArticlesAsync(int count = 10)
        {
            if (count < 1 || count > 100) count = 10;

            var articles = await _newsArticleRepos.GetRecentNewsArticlesAsync(count);
            return articles.Select(MapToDto).ToList();
        }

        public async Task<NewsArticleDto> CreateNewsArticleAsync(CreateNewsArticle request)
        {
            // Validate category exists
            var category = await _categoryRepos.GetCategoryByIdAsync(request.CategoryId);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found");
            }

            // Handle admin account (CreatedById = 0)
            // Find an actual admin user in the database to use as CreatedById
            int createdById = request.CreatedById;
            if (createdById == 0)
            {
                var adminUsers = await _userRepos.GetUsersByRoleAsync(3); // Role 3 = Admin
                if (adminUsers != null && adminUsers.Any())
                {
                    // Use the first admin user found
                    createdById = adminUsers.First().AccountId;
                }
                else
                {
                    throw new InvalidOperationException("No admin user found in database. Cannot create article with admin account.");
                }
            }

            // Validate that the user exists
            var user = await _userRepos.GetUserByIdAsync(createdById);
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {createdById} not found");
            }

            var newsArticle = new NewsArticle
            {
                NewsTitle = request.NewsTitle,
                NewsContent = request.NewsContent,
                Headline = request.Headline,
                NewsSource = request.NewsSource,
                CategoryId = request.CategoryId,
                NewsStatus = request.NewsStatus,
                CreatedById = createdById,
                IsActive = request.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            var result = await _newsArticleRepos.CreateNewsArticleAsync(newsArticle, request.TagIds);
            if (result > 0)
            {
                var createdArticle = await _newsArticleRepos.GetNewsArticleByIdAsync(newsArticle.NewsArticleId);
                return MapToDto(createdArticle!);
            }

            throw new InvalidOperationException("Failed to create news article");
        }

        public async Task<NewsArticleDto> UpdateNewsArticleAsync(int id, UpdateNewsArticle request)
        {
            var newsArticle = await _newsArticleRepos.GetNewsArticleByIdAsync(id);
            if (newsArticle == null)
            {
                throw new InvalidOperationException("News article not found");
            }

            // Validate category if provided
            if (request.CategoryId.HasValue)
            {
                var category = await _categoryRepos.GetCategoryByIdAsync(request.CategoryId.Value);
                if (category == null)
                {
                    throw new InvalidOperationException("Category not found");
                }
                newsArticle.CategoryId = request.CategoryId.Value;
            }

            // Update properties
            if (!string.IsNullOrEmpty(request.NewsTitle))
                newsArticle.NewsTitle = request.NewsTitle;
            if (!string.IsNullOrEmpty(request.NewsContent))
                newsArticle.NewsContent = request.NewsContent;
            if (request.Headline != null)
                newsArticle.Headline = request.Headline;
            if (request.NewsSource != null)
                newsArticle.NewsSource = request.NewsSource;
            if (!string.IsNullOrEmpty(request.NewsStatus))
                newsArticle.NewsStatus = request.NewsStatus;
            if (request.UpdatedById.HasValue)
                newsArticle.UpdatedById = request.UpdatedById;
            newsArticle.IsActive = request.IsActive;
            newsArticle.ModifiedDate = DateTime.UtcNow;

            var result = await _newsArticleRepos.UpdateNewsArticleAsync(newsArticle, request.TagIds);
            if (result > 0)
            {
                var updatedArticle = await _newsArticleRepos.GetNewsArticleByIdAsync(id);
                return MapToDto(updatedArticle!);
            }

            throw new InvalidOperationException("Failed to update news article");
        }

        public async Task<bool> DeleteNewsArticleAsync(int id)
        {
            var newsArticle = await _newsArticleRepos.GetNewsArticleByIdAsync(id);
            if (newsArticle == null)
            {
                throw new InvalidOperationException("News article not found");
            }

            return await _newsArticleRepos.DeleteNewsArticleAsync(newsArticle);
        }

        private NewsArticleDto MapToDto(NewsArticle article)
        {
            return new NewsArticleDto
            {
                NewsArticleId = article.NewsArticleId,
                NewsTitle = article.NewsTitle,
                Headline = article.Headline,
                NewsContent = article.NewsContent,
                NewsSource = article.NewsSource,
                CategoryId = article.CategoryId,
                CategoryName = article.Category?.CategoryName ?? string.Empty,
                NewsStatus = article.NewsStatus,
                CreatedById = article.CreatedById,
                CreatedByName = article.CreatedBy?.AccountName ?? string.Empty,
                UpdatedById = article.UpdatedById,
                UpdatedByName = article.UpdatedBy?.AccountName,
                IsActive = article.IsActive,
                CreatedDate = article.CreatedDate,
                ModifiedDate = article.ModifiedDate,
                Tags = article.Tags?.Select(t => t.TagName).ToList() ?? new List<string>()
            };
        }
    }
}


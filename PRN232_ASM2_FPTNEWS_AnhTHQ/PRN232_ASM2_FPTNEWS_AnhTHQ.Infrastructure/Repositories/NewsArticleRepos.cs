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
    public class NewsArticleRepos : INewsArticleRepos
    {
        private readonly NewsArticleDAO _newsArticleDAO;

        public NewsArticleRepos(NewsArticleDAO newsArticleDAO)
        {
            _newsArticleDAO = newsArticleDAO;
        }

        public Task<int> CreateNewsArticleAsync(NewsArticle newsArticle, List<int>? tagIds = null)
            => _newsArticleDAO.CreateNewsArticleAsync(newsArticle, tagIds);

        public Task<int> UpdateNewsArticleAsync(NewsArticle newsArticle, List<int>? tagIds = null)
            => _newsArticleDAO.UpdateNewsArticleAsync(newsArticle, tagIds);

        public Task<bool> DeleteNewsArticleAsync(NewsArticle newsArticle)
            => _newsArticleDAO.DeleteNewsArticleAsync(newsArticle);

        public Task<NewsArticle?> GetNewsArticleByIdAsync(int id)
            => _newsArticleDAO.GetNewsArticleByIdAsync(id);

        public Task<List<NewsArticle>> GetAllNewsArticlesAsync()
            => _newsArticleDAO.GetAllNewsArticlesAsync();

        public Task<List<NewsArticle>> GetNewsArticlesByCategoryAsync(int categoryId)
            => _newsArticleDAO.GetNewsArticlesByCategoryAsync(categoryId);

        public Task<List<NewsArticle>> GetNewsArticlesByStatusAsync(string status)
            => _newsArticleDAO.GetNewsArticlesByStatusAsync(status);

        public Task<List<NewsArticle>> GetNewsArticlesByAuthorAsync(int authorId)
            => _newsArticleDAO.GetNewsArticlesByAuthorAsync(authorId);

        public Task<List<NewsArticle>> SearchNewsArticlesAsync(string searchTerm)
            => _newsArticleDAO.SearchNewsArticlesAsync(searchTerm);

        public Task<(List<NewsArticle> articles, int totalCount)> GetNewsArticlesPaginatedAsync(
            int pageNumber,
            int pageSize,
            string? status = null,
            int? categoryId = null)
            => _newsArticleDAO.GetNewsArticlesPaginatedAsync(pageNumber, pageSize, status, categoryId);

        public Task<List<NewsArticle>> GetRecentNewsArticlesAsync(int count = 10)
            => _newsArticleDAO.GetRecentNewsArticlesAsync(count);

        public Task<bool> NewsArticleExistsAsync(int id)
            => _newsArticleDAO.NewsArticleExistsAsync(id);
    }
}

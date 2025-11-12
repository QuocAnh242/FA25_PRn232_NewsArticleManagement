using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces
{
    public interface INewsArticleRepos
    {
        Task<int> CreateNewsArticleAsync(NewsArticle newsArticle, List<int>? tagIds = null);
        Task<int> UpdateNewsArticleAsync(NewsArticle newsArticle, List<int>? tagIds = null);
        Task<bool> DeleteNewsArticleAsync(NewsArticle newsArticle);
        Task<NewsArticle?> GetNewsArticleByIdAsync(int id);
        Task<List<NewsArticle>> GetAllNewsArticlesAsync();
        Task<List<NewsArticle>> GetNewsArticlesByCategoryAsync(int categoryId);
        Task<List<NewsArticle>> GetNewsArticlesByStatusAsync(string status);
        Task<List<NewsArticle>> GetNewsArticlesByAuthorAsync(int authorId);
        Task<List<NewsArticle>> SearchNewsArticlesAsync(string searchTerm);
        Task<(List<NewsArticle> articles, int totalCount)> GetNewsArticlesPaginatedAsync(
            int pageNumber,
            int pageSize,
            string? status = null,
            int? categoryId = null);
        Task<List<NewsArticle>> GetRecentNewsArticlesAsync(int count = 10);
        Task<bool> NewsArticleExistsAsync(int id);
    }
}

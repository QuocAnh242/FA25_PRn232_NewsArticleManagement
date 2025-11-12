using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces
{
    public interface INewsArticleService
    {
        Task<List<NewsArticleDto>> GetAllNewsArticlesAsync();
        Task<NewsArticleDto?> GetNewsArticleByIdAsync(int id);
        Task<List<NewsArticleDto>> GetNewsArticlesByCategoryAsync(int categoryId);
        Task<List<NewsArticleDto>> GetNewsArticlesByStatusAsync(string status);
        Task<List<NewsArticleDto>> GetNewsArticlesByAuthorAsync(int authorId);
        Task<List<NewsArticleDto>> SearchNewsArticlesAsync(string searchTerm);
        Task<(List<NewsArticleDto> articles, int totalCount, int pageNumber, int pageSize, int totalPages)> GetNewsArticlesPaginatedAsync(
            int pageNumber, int pageSize, string? status = null, int? categoryId = null);
        Task<List<NewsArticleDto>> GetRecentNewsArticlesAsync(int count = 10);
        Task<NewsArticleDto> CreateNewsArticleAsync(CreateNewsArticle request);
        Task<NewsArticleDto> UpdateNewsArticleAsync(int id, UpdateNewsArticle request);
        Task<bool> DeleteNewsArticleAsync(int id);
    }
}


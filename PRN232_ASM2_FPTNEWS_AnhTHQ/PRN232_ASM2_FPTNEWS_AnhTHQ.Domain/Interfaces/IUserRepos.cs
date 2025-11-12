using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces
{
    public interface IUserRepos
    {
        Task<int> CreateUserAsync(User user);
        Task<int> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(User user);
        Task<User?> GetUserByIdAsync(int id);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByEmailAsync(string email);
        Task<List<User>> GetUsersByRoleAsync(int role);
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
        Task<List<User>> SearchUsersAsync(string searchTerm);
        Task<(List<User> users, int totalCount)> GetUsersPaginatedAsync(int pageNumber, int pageSize, int? role = null);
    }
}

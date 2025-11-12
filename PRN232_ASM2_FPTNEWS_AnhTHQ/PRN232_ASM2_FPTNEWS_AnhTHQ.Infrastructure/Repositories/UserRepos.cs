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
    public class UserRepos : IUserRepos
    {
        private readonly UserDAO _userDAO;

        public UserRepos(UserDAO userDAO)
        {
            _userDAO = userDAO;
        }

        public async Task<int> CreateUserAsync(User user)
        {
            return await _userDAO.CreateUserAsync(user);
        }

        public async Task<int> UpdateUserAsync(User user)
        {
            return await _userDAO.UpdateUserAsync(user);
        }

        public async Task<bool> DeleteUserAsync(User user)
        {
            return await _userDAO.DeleteUserAsync(user);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userDAO.GetUserByIdAsync(id);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _userDAO.GetAllUsersAsync();
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userDAO.GetUserByEmailAsync(email);
        }

        public async Task<List<User>> GetUsersByRoleAsync(int role)
        {
            return await _userDAO.GetUsersByRoleAsync(role);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            return await _userDAO.EmailExistsAsync(email, excludeUserId);
        }

        public async Task<List<User>> SearchUsersAsync(string searchTerm)
        {
            return await _userDAO.SearchUsersAsync(searchTerm);
        }

        public async Task<(List<User> users, int totalCount)> GetUsersPaginatedAsync(
            int pageNumber,
            int pageSize,
            int? role = null)
        {
            return await _userDAO.GetUsersPaginatedAsync(pageNumber, pageSize, role);
        }
    }
}

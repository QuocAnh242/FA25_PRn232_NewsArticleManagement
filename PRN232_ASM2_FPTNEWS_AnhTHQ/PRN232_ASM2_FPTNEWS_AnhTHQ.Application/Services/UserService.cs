using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepos _userRepos;

        public UserService(IUserRepos userRepos)
        {
            _userRepos = userRepos;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepos.GetAllUsersAsync();
            return users.Select(MapToDto).ToList();
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepos.GetUserByIdAsync(id);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepos.GetUserByEmailAsync(email);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<List<UserDto>> GetUsersByRoleAsync(int role)
        {
            var users = await _userRepos.GetUsersByRoleAsync(role);
            return users.Select(MapToDto).ToList();
        }

        public async Task<List<UserDto>> SearchUsersAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                throw new ArgumentException("Search term is required", nameof(searchTerm));
            }

            var users = await _userRepos.SearchUsersAsync(searchTerm);
            return users.Select(MapToDto).ToList();
        }

        public async Task<(List<UserDto> users, int totalCount, int pageNumber, int pageSize, int totalPages)> GetUsersPaginatedAsync(
            int pageNumber, int pageSize, int? role = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var (users, totalCount) = await _userRepos.GetUsersPaginatedAsync(pageNumber, pageSize, role);
            var userDtos = users.Select(MapToDto).ToList();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return (userDtos, totalCount, pageNumber, pageSize, totalPages);
        }

        public async Task<UserDto> CreateUserAsync(CreateUser request)
        {
            // Check if email already exists
            if (await _userRepos.EmailExistsAsync(request.AccountEmail))
            {
                throw new InvalidOperationException("Email already exists");
            }

            var user = new User
            {
                AccountName = request.AccountName,
                AccountEmail = request.AccountEmail,
                AccountPassword = request.AccountPassword,
                AccountRole = request.AccountRole
            };

            var result = await _userRepos.CreateUserAsync(user);
            if (result > 0)
            {
                var createdUser = await _userRepos.GetUserByIdAsync(user.AccountId);
                return MapToDto(createdUser!);
            }

            throw new InvalidOperationException("Failed to create user");
        }

        public async Task<UserDto> UpdateUserAsync(int id, UpdateUser request)
        {
            var user = await _userRepos.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            // Check if email already exists (excluding current user)
            if (!string.IsNullOrEmpty(request.AccountEmail) && 
                await _userRepos.EmailExistsAsync(request.AccountEmail, id))
            {
                throw new InvalidOperationException("Email already exists");
            }

            // Update properties
            if (!string.IsNullOrEmpty(request.AccountName))
                user.AccountName = request.AccountName;
            if (!string.IsNullOrEmpty(request.AccountEmail))
                user.AccountEmail = request.AccountEmail;
            if (!string.IsNullOrEmpty(request.AccountPassword))
                user.AccountPassword = request.AccountPassword;
            if (request.AccountRole.HasValue)
                user.AccountRole = request.AccountRole.Value;

            var result = await _userRepos.UpdateUserAsync(user);
            if (result > 0)
            {
                var updatedUser = await _userRepos.GetUserByIdAsync(id);
                return MapToDto(updatedUser!);
            }

            throw new InvalidOperationException("Failed to update user");
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepos.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            return await _userRepos.DeleteUserAsync(user);
        }

        private string GetRoleName(int roleId)
        {
            return roleId switch
            {
                1 => "Staff",
                2 => "Lecturer",
                3 => "Admin",
                4 => "Member",
                _ => "Guest"
            };
        }

        private UserDto MapToDto(User user)
        {
            return new UserDto
            {
                AccountId = user.AccountId,
                AccountName = user.AccountName,
                AccountEmail = user.AccountEmail,
                AccountRole = user.AccountRole,
                RoleName = GetRoleName(user.AccountRole),
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}


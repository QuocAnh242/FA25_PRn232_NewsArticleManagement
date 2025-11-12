using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<List<UserDto>> GetUsersByRoleAsync(int role);
        Task<List<UserDto>> SearchUsersAsync(string searchTerm);
        Task<(List<UserDto> users, int totalCount, int pageNumber, int pageSize, int totalPages)> GetUsersPaginatedAsync(
            int pageNumber, int pageSize, int? role = null);
        Task<UserDto> CreateUserAsync(CreateUser request);
        Task<UserDto> UpdateUserAsync(int id, UpdateUser request);
        Task<bool> DeleteUserAsync(int id);
    }
}


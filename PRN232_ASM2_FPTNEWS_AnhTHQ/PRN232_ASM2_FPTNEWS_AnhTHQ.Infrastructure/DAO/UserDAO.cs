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
    public class UserDAO
    {
        private readonly FPTNewsContext _context;

        public UserDAO(FPTNewsContext context)
        {
            _context = context;
        }
        public async Task<int> CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            return await _context.SaveChangesAsync();
        }
        public async Task<int> UpdateUserAsync(User user)
        {
            _context.Users.Attach(user);
            _context.Entry(user).State = EntityState.Modified;
            return await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteUserAsync(User user)
        {
            if (_context.Entry(user).State == EntityState.Detached)
            {
                _context.Users.Attach(user);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<User?> GetUserByIdAsync(int id)
        {
            var entity = await _context.Users
                .FirstOrDefaultAsync(u => u.AccountId == id);

            if (entity != null)
            {
                _context.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var entity = await _context.Users
                .FirstOrDefaultAsync(u => u.AccountEmail == email);

            if (entity != null)
            {
                _context.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }

        public async Task<List<User>> GetUsersByRoleAsync(int role)
        {
            return await _context.Users
                .Where(u => u.AccountRole == role)
                .ToListAsync();
        }
        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            var query = _context.Users.Where(u => u.AccountEmail == email);

            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.AccountId != excludeUserId.Value);
            }

            return await query.AnyAsync();
        }
        public async Task<List<User>> SearchUsersAsync(string searchTerm)
        {
            return await _context.Users
                .Where(u => u.AccountName.Contains(searchTerm) ||
                           u.AccountEmail.Contains(searchTerm))
                .ToListAsync();
        }
        public async Task<(List<User> users, int totalCount)> GetUsersPaginatedAsync(
            int pageNumber,
            int pageSize,
            int? role = null)
        {
            var query = _context.Users.AsQueryable();

            if (role.HasValue)
            {
                query = query.Where(u => u.AccountRole == role.Value);
            }

            var totalCount = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.AccountName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (users, totalCount);
        }
    }
}

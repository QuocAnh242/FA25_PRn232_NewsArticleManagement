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
    public class AuthDAO
    {
        private readonly FPTNewsContext _context;

        public AuthDAO(FPTNewsContext context)
        {
            _context = context;
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            return await _context.Users
                .Where(x => x.AccountEmail == email && x.AccountPassword == password)
                .FirstOrDefaultAsync();
        }

        public async Task<User> Register(string email, string password, string fullName)
        {
            var newUser = new User
            {
                AccountEmail = email,
                AccountPassword = password,
                AccountName = fullName,
                AccountRole = 4 // Default to Member role
            };

            // Use _context from the base class
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return newUser;
        }

        public async Task<User> GetUserByEmail(string email)
        {
            // Use _context from the base class
            return await _context.Users
                .Where(x => x.AccountEmail == email)
                .FirstOrDefaultAsync();
        }

        public async Task<User> GetUserById(int userId)
        {
            var entity = await _context.Users.FindAsync(userId);
            if (entity != null)
            {
                _context.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }
    }
}

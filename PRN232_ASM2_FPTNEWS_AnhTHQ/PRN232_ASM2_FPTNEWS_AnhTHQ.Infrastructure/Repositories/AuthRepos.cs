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
    public class AuthRepos : IAuthRepos
    {
        private readonly AuthDAO _authDAO;

        public AuthRepos(AuthDAO authDAO)
        {
            _authDAO = authDAO;
        }

        public Task<User> GetUserByEmail(string email)
        => _authDAO.GetUserByEmail(email);

        public async Task<User> Login(string email, string password)
        => await _authDAO.LoginAsync(email, password);

        public async Task<User> Register(string email, string password, string fullName)
        {
            return await _authDAO.Register(email, password, fullName);
        }

        public async Task<User> GetUserById(int userId)
        {
            return await _authDAO.GetUserById(userId);
        }

    }
}

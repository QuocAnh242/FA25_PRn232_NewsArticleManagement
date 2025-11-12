using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces
{
    public interface IAuthRepos
    {
        Task<User> Login(string email, string password);

        Task<User> Register(string email, string password, string fullName);

        Task<User> GetUserByEmail(string email);

        Task<User> GetUserById(int userId);
    }
}

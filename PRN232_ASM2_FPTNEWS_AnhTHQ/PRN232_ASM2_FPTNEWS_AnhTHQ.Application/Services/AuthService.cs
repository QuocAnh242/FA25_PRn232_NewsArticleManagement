using Microsoft.Extensions.Configuration;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepos _authRepo;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;

        public AuthService(IAuthRepos authRepo, IJwtService jwtService, IConfiguration configuration)
        {
            _authRepo = authRepo;
            _jwtService = jwtService;
            _configuration = configuration;
        }

        public async Task<LoginResponse> Authenticate(LoginRequest request)
        {
            var adminEmail = _configuration["AppSettings:AdminAccount:Email"];
            var adminPassword = _configuration["AppSettings:AdminAccount:Password"];
            var adminRole = int.TryParse(_configuration["AppSettings:AdminAccount:Role"], out var parsedAdminRole) ? parsedAdminRole : 3;
            var adminName = _configuration["AppSettings:AdminAccount:Name"] ?? "Administrator";

            if (!string.IsNullOrEmpty(adminEmail) &&
                request.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) &&
                request.Password == adminPassword)
            {
                var adminRoleName = GetRoleName(adminRole);
                var adminRoles = new List<string> { adminRoleName };

                var adminToken = _jwtService.GenerateToken(
                    "0",
                    adminEmail,
                    adminRoles
                );

                return new LoginResponse
                {
                    Token = adminToken,
                    Role = adminRoleName,
                    UserId = 0,
                    UserName = adminName
                };
            }

            var account = await _authRepo.Login(request.Email, request.Password);
            if (account == null)
            {
                return null;
            }

            string roleName = GetRoleName(account.AccountRole);

            var userRoles = new List<string>();
            if (account.AccountRole != 0)
            {
                userRoles.Add(roleName);
            }

            var token = _jwtService.GenerateToken(
                account.AccountId.ToString(),
                account.AccountEmail ?? string.Empty,
                userRoles
            );

            var refresh = _jwtService.GenerateRefreshToken();

            return new LoginResponse
            {
                Token = token,
                Role = roleName,
                UserId = account.AccountId,
                UserName = account.AccountName
            };
        }

        public async Task<RegisterResponse> Register(RegisterRequest request)
        {
            var adminEmail = _configuration["AppSettings:AdminAccount:Email"];

            if (!string.IsNullOrEmpty(adminEmail) &&
                request.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase))
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "This email address is reserved and cannot be used for registration"
                };
            }

            var existingUser = await _authRepo.GetUserByEmail(request.Email);
            if (existingUser != null)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "User with this email already exists"
                };
            }

            // Register new user
            var newUser = await _authRepo.Register(request.Email, request.Password, request.FullName);
            if (newUser == null)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Registration failed"
                };
            }

            return new RegisterResponse
            {
                Success = true,
                Message = "Registration successful",
                UserId = newUser.AccountId
            };
        }

        private string GetRoleName(int roleId)
        {
            return roleId switch
            {
                1 => "Staff",      // Can create news articles
                2 => "Lecturer",   // Lecturer role
                3 => "Admin",  // Admin role from config
                4 => "Member",     // Member role
                _ => "Guest"       // Default/unknown role
            };
        }
        public bool CanCreateNewsArticles(int roleId)
        {
            return roleId == 1 || roleId == 3;
        }
        public bool IsAdmin(int roleId)
        {
            return roleId == 3;
        }
        public bool IsStaff(int roleId)
        {
            return roleId == 1;
        }
        public bool IsLecturer(int roleId)
        {
            return roleId == 2;
        }
    }
}

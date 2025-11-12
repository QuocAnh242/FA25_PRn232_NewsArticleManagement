using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> Authenticate(LoginRequest request);
        Task<RegisterResponse> Register(RegisterRequest request);
    }
}


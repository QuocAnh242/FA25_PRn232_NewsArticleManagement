using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.ErrorReponse;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<LoginResponse>.Error(error.Message, error.StatusCode));
                }

                var response = await _authService.Authenticate(request);
                if (response == null)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return Unauthorized(ApiResponse<LoginResponse>.Error("Invalid username or password", 401));
                }

                return Ok(ApiResponse<LoginResponse>.Success(response, "Login successful"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<LoginResponse>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<RegisterResponse>.Error(error.Message, error.StatusCode));
                }

                var response = await _authService.Register(request);

                if (!response.Success)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<RegisterResponse>.Error(response.Message, error.StatusCode));
                }

                return Ok(ApiResponse<RegisterResponse>.Success(response, "Registration successful"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<RegisterResponse>.Error(error.Message, error.StatusCode));
            }
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.ErrorReponse;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetAllUsers()
        {
            try
            {
                var userDtos = await _userService.GetAllUsersAsync();
                return Ok(ApiResponse<List<UserDto>>.Success(userDtos, "Users retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<UserDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(int id)
        {
            try
            {
                var userDto = await _userService.GetUserByIdAsync(id);
                if (userDto == null)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40403);
                    return NotFound(ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
                }

                return Ok(ApiResponse<UserDto>.Success(userDto, "User retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("email/{email}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserByEmail(string email)
        {
            try
            {
                var userDto = await _userService.GetUserByEmailAsync(email);
                if (userDto == null)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40403);
                    return NotFound(ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
                }

                return Ok(ApiResponse<UserDto>.Success(userDto, "User retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("role/{role}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetUsersByRole(int role)
        {
            try
            {
                var userDtos = await _userService.GetUsersByRoleAsync(role);
                return Ok(ApiResponse<List<UserDto>>.Success(userDtos, "Users retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<UserDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("search")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<List<UserDto>>>> SearchUsers([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<List<UserDto>>.Error("Search term is required", error.StatusCode));
                }

                var userDtos = await _userService.SearchUsersAsync(searchTerm);
                return Ok(ApiResponse<List<UserDto>>.Success(userDtos, "Search results retrieved successfully"));
            }
            catch (ArgumentException ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                return BadRequest(ApiResponse<List<UserDto>>.Error(ex.Message, error.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<List<UserDto>>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpGet("paginated")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<object>>> GetUsersPaginated(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? role = null)
        {
            try
            {
                var (userDtos, totalCount, pageNum, pageSz, totalPages) = await _userService.GetUsersPaginatedAsync(pageNumber, pageSize, role);

                var response = new
                {
                    Users = userDtos,
                    TotalCount = totalCount,
                    PageNumber = pageNum,
                    PageSize = pageSz,
                    TotalPages = totalPages
                };

                return Ok(ApiResponse<object>.Success(response, "Users retrieved successfully"));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPost]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUser request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
                }

                var userDto = await _userService.CreateUserAsync(request);
                return CreatedAtAction(nameof(GetUserById), new { id = userDto.AccountId },
                    ApiResponse<UserDto>.Success(userDto, "User created successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("already exists"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40901);
                    return Conflict(ApiResponse<UserDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error2.StatusCode, ApiResponse<UserDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(int id, [FromBody] UpdateUser request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
                }

                var userDto = await _userService.UpdateUserAsync(id, request);
                return Ok(ApiResponse<UserDto>.Success(userDto, "User updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40403);
                    return NotFound(ApiResponse<UserDto>.Error(ex.Message, error.StatusCode));
                }
                if (ex.Message.Contains("already exists"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40901);
                    return Conflict(ApiResponse<UserDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error2.StatusCode, ApiResponse<UserDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpPut("profile")]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateProfile([FromBody] UpdateUser request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40001);
                    return BadRequest(ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
                }

                // Get current user ID from JWT token
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40101);
                    return Unauthorized(ApiResponse<UserDto>.Error("Invalid user token", error.StatusCode));
                }

                // Users can only update their own profile (name, email, password)
                // Prevent role changes through this endpoint
                var updateRequest = new UpdateUser
                {
                    AccountName = request.AccountName,
                    AccountEmail = request.AccountEmail,
                    AccountPassword = request.AccountPassword,
                    AccountRole = null // Prevent role changes
                };

                var userDto = await _userService.UpdateUserAsync(currentUserId, updateRequest);
                return Ok(ApiResponse<UserDto>.Success(userDto, "Profile updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40403);
                    return NotFound(ApiResponse<UserDto>.Error(ex.Message, error.StatusCode));
                }
                if (ex.Message.Contains("already exists"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40901);
                    return Conflict(ApiResponse<UserDto>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB40002);
                return BadRequest(ApiResponse<UserDto>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<UserDto>.Error(error.Message, error.StatusCode));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (result)
                {
                    return Ok(ApiResponse<object>.Success("User deleted successfully"));
                }

                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error("Failed to delete user", error.StatusCode));
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    var error = ErrorCodes.GetError(ErrorCodes.HB40403);
                    return NotFound(ApiResponse<object>.Error(ex.Message, error.StatusCode));
                }
                var error2 = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error2.StatusCode, ApiResponse<object>.Error(ex.Message, error2.StatusCode));
            }
            catch (Exception ex)
            {
                var error = ErrorCodes.GetError(ErrorCodes.HB50001);
                return StatusCode(error.StatusCode, ApiResponse<object>.Error(error.Message, error.StatusCode));
            }
        }
    }
}


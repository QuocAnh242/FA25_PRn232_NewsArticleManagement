using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateRefreshToken();
        string GenerateToken(string memberId, string email, IList<string> roles = null);
        ClaimsPrincipal ValidateToken(string token);
    }
}

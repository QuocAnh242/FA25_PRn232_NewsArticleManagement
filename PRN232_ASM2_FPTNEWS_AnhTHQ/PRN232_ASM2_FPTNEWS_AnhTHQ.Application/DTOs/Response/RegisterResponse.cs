using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response
{
    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public int? UserId { get; set; }
    }
}

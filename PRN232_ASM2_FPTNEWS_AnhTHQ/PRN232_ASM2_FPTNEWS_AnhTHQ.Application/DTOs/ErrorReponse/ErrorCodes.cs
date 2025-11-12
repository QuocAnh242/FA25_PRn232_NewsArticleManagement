using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.ErrorReponse
{
    public static class ErrorCodes
    {
        public const string HB40001 = "HB40001";

        public const string HB40101 = "HB40101";

        public const string HB40301 = "HB40301";

        public const string HB40401 = "HB40401";

        public const string HB50001 = "HB50001";
        public const string HB40002 = "HB40002";
        public const string HB40003 = "HB40003";
        public const string HB40402 = "HB40402";
        public const string HB40403 = "HB40403";
        public const string HB40901 = "HB40901";

        public static readonly Dictionary<string, (int StatusCode, string Message)> ErrorMessages = new()
        {
            { HB40001, (400, "Missing/invalid input") },
            { HB40002, (400, "Invalid request data") },
            { HB40003, (400, "Validation failed") },
            { HB40101, (401, "Token missing/invalid") },
            { HB40301, (403, "Permission denied") },
            { HB40401, (404, "Resource not found") },
            { HB40402, (404, "Category not found") },
            { HB40403, (404, "User not found") },
            { HB40901, (409, "Resource already exists") },
            { HB50001, (500, "Internal server error") }
        };
        public static (int StatusCode, string Message) GetError(string errorCode)
        {
            return ErrorMessages.TryGetValue(errorCode, out var error)
                ? error
                : (500, "Unknown error");
        }
    }
}

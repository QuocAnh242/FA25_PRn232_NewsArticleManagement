namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Response
{
    public class ApiResponse<T>
    {
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public T? Data { get; set; }

        public ApiResponse()
        {
        }

        public static ApiResponse<T> Success(T data, string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Message = message,
                StatusCode = statusCode,
                Data = data
            };
        }

        public static ApiResponse<T> Success(string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Message = message,
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> Error(string message, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                Message = message,
                StatusCode = statusCode
            };
        }
    }

    public class ApiResponse : ApiResponse<object>
    {
        public ApiResponse() : base()
        {
        }
    }
}

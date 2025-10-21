namespace DTOS
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string? Error { get; set; }

        // ------------------ FACTORY HELPERS ------------------

        // ✅ 200 OK
        public static ApiResponse<T> Ok(T data, string? message = null)
            => new()
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = message ?? "OK",
                Data = data
            };

        // ✅ 201 Created
        public static ApiResponse<T> Created(T data, string? message = null)
            => new()
            {
                StatusCode = 201,
                IsSuccess = true,
                Message = message ?? "Resource created successfully",
                Data = data
            };

        // ✅ 204 No Content
        public static ApiResponse<T> NoContent(string? message = null)
            => new()
            {
                StatusCode = 204,
                IsSuccess = true,
                Message = message ?? "No content",
                Data = default
            };

        // ❌ 400 Bad Request
        public static ApiResponse<T> BadRequest(string error, string? message = null)
            => new()
            {
                StatusCode = 400,
                IsSuccess = false,
                Message = message ?? "Bad request",
                Error = error
            };

        // ❌ 401 Unauthorized
        public static ApiResponse<T> Unauthorized(string error = "Unauthorized access")
            => new()
            {
                StatusCode = 401,
                IsSuccess = false,
                Message = "Unauthorized",
                Error = error
            };

        // ❌ 403 Forbidden
        public static ApiResponse<T> Forbidden(string error = "Access denied")
            => new()
            {
                StatusCode = 403,
                IsSuccess = false,
                Message = "Forbidden",
                Error = error
            };

        // ❌ 404 Not Found
        public static ApiResponse<T> NotFound(string error = "Resource not found")
            => new()
            {
                StatusCode = 404,
                IsSuccess = false,
                Message = "Not Found",
                Error = error
            };

        // ❌ 409 Conflict
        public static ApiResponse<T> Conflict(string error = "Conflict detected")
            => new()
            {
                StatusCode = 409,
                IsSuccess = false,
                Message = "Conflict",
                Error = error
            };

        // ❌ 422 Unprocessable Entity (Validation Error)
        public static ApiResponse<T> ValidationError(string error = "Validation failed")
            => new()
            {
                StatusCode = 422,
                IsSuccess = false,
                Message = "Unprocessable Entity",
                Error = error
            };

        // ❌ 500 Internal Server Error
        public static ApiResponse<T> ServerError(string error = "Internal server error")
            => new()
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = "Internal Server Error",
                Error = error
            };
    }
}

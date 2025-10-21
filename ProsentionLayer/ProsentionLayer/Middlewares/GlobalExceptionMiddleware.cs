using DTOS;
using System.Net;
using System.Text.Json;

namespace PresentationLayer.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log the exception details with stack trace
                _logger.LogError(ex, $"[GlobalExceptionMiddleware] Unhandled exception: {ex.Message}");

                // Handle the exception and return a unified response
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var statusCode = ex switch
            {
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                KeyNotFoundException => (int)HttpStatusCode.NotFound,
                ArgumentException => (int)HttpStatusCode.BadRequest,
                InvalidOperationException => (int)HttpStatusCode.Conflict,
                _ => (int)HttpStatusCode.InternalServerError
            };

            // Apply the determined status code to the HTTP response
            context.Response.StatusCode = statusCode;

            // Build ApiResponse object depending on the exception type
            var response = statusCode switch
            {
                400 => ApiResponse<object>.BadRequest(ex.Message),
                401 => ApiResponse<object>.Unauthorized(ex.Message),
                404 => ApiResponse<object>.NotFound(ex.Message),
                409 => ApiResponse<object>.Conflict(ex.Message),
                _ => ApiResponse<object>.ServerError(ex.Message)
            };

            // Configure JSON serialization: camelCase naming and indentation
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            // Serialize the ApiResponse and send it back to the client
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}

using backend_lab12.Models;
using System.Net;
using System.Text.Json;

namespace backend_lab12.Middleware;

// глобальная обработка необработанных исключений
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
            // здесь ошибки не обработанные фильтрами
            _logger.LogError(ex, "необработанное исключение: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, errorType, message) = exception switch
        {
            ArgumentException => (HttpStatusCode.BadRequest, "ArgumentError", exception.Message),
            KeyNotFoundException => (HttpStatusCode.NotFound, "NotFound", exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized", "Доступ запрещён."),
            _ => (HttpStatusCode.InternalServerError, "ServerError", "Внутренняя ошибка сервера.")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse
        {
            Type = errorType,
            Message = message,
            Details = new { exceptionType = exception.GetType().Name }
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
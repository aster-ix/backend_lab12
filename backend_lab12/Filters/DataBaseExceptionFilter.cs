using backend_lab12.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace backend_lab12.Filters;

// фильтр для обработки ошибок базы данных
public class DatabaseExceptionFilter : IExceptionFilter
{
    private readonly ILogger<DatabaseExceptionFilter> _logger;

    public DatabaseExceptionFilter(ILogger<DatabaseExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        // будет обрабатывать только БД исключения
        if (context.Exception is DbUpdateException dbEx)
        {
            _logger.LogError(dbEx, "ошибка при обновлении базы данных");

            var error = new ErrorResponse
            {
                Type = "DatabaseError",
                Message = GetFriendlyMessage(dbEx),
                Details = new { innerError = dbEx.InnerException?.Message }
            };

            context.Result = new ObjectResult(error)
            {
                StatusCode = StatusCodes.Status409Conflict
            };


            context.ExceptionHandled = true;
        }
    }

    // Преобразуем техническое сообщение в понятное пользователю
    private static string GetFriendlyMessage(DbUpdateException ex)
    {
        // Проверяем PostgreSQL-ошибки через inner exception
        if (ex.InnerException is PostgresException pgEx)
        {
            return pgEx.SqlState switch
            {
                "23505" => "Запись с такими данными уже существует (нарушение уникальности).",
                "23503" => "Нельзя удалить запись: на неё ссылаются другие данные.",
                "23502" => "Одно из обязательных полей не заполнено.",
                _ => $"Ошибка базы данных (код: {pgEx.SqlState})."
            };
        }

        return "Произошла ошибка при сохранении данных.";
    }
}
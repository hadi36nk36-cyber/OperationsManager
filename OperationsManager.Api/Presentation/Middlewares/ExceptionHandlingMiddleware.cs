using System.Data.Common;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(
                ex,
                "Exception occurred. TraceId: {TraceId}",
                context.TraceIdentifier);

            if (context.Response.HasStarted)
                throw;

            var (statusCode, message) = GetErrorResponse(ex);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType =
                "application/json; charset=utf-8";

            await context.Response.WriteAsJsonAsync(new
            {
                StatusCode = statusCode,
                Message = message,
                TraceId = context.TraceIdentifier
            });
        }
    }

    #region Error Handling

    private static (int StatusCode, string Message) GetErrorResponse(
        Exception exception)
    {
        // Domain Exceptions
        switch (exception)
        {
            case NotFoundException ex:
                return (404, ex.Message);

            case AuthenticationException ex:
                return (401, ex.Message);

            case DuplicateException ex:
                return (409, ex.Message);

            case OperationNotAllowedException ex:
                return (409, ex.Message);

            case BusinessException ex:
                return (400, ex.Message);

            case DatabaseException:
                return DatabaseError(exception);


        }

        // Database Dependency Errors
        if (IsForeignKeyViolation(exception))
        {
            return (
                409,
                "امکان انجام عملیات وجود ندارد؛ زیرا این رکورد به اطلاعات دیگری وابسته است."
            );
        }

        // Database Errors
        if (IsDatabaseException(exception))
            return DatabaseError(exception);

        // Unknown Errors
        return (
            500,
            "خطای غیرمنتظره‌ای در سرور رخ داده است."
        );
    }

    private static (int StatusCode, string Message) DatabaseError(
        Exception exception)
    {
        if (IsForeignKeyViolation(exception))
        {
            return (
                409,
                "امکان انجام عملیات وجود ندارد؛ زیرا این رکورد به اطلاعات دیگری وابسته است."
            );
        }

        return (
            500,
            "خطای پایگاه داده رخ داده است."
        );
    }

    #endregion

    #region Database Detection

    private static bool IsDatabaseException(Exception exception)
    {
        return GetExceptionChain(exception).Any(ex =>
            ex is DbException ||
            ex is DbUpdateException ||
            ex is DatabaseException);
    }

    #endregion

    #region Foreign Key Detection

    private static bool IsForeignKeyViolation(Exception exception)
    {
        foreach (var ex in GetExceptionChain(exception))
        {
            // SQL Server
            if (GetIntProperty(ex, "Number") == 547 &&
                (ex.Message.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) ||
                 ex.Message.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase)))
                return true;

            // PostgreSQL
            if (GetStringProperty(ex, "SqlState") == "23503")
                return true;

            // MySQL
            if (GetIntProperty(ex, "Number") is 1451 or 1452)
                return true;

            // SQLite
            if (GetIntProperty(ex, "SqliteExtendedErrorCode") == 787)
                return true;
        }

        return false;
    }

    #endregion

    #region Exception Helpers

    private static IEnumerable<Exception> GetExceptionChain(
        Exception exception)
    {
        for (var current = exception;
             current != null;
             current = current.InnerException!)
        {
            yield return current;
        }
    }

    private static int? GetIntProperty(
        Exception exception,
        string propertyName)
    {
        var property = exception.GetType().GetProperty(
            propertyName,
            BindingFlags.Public | BindingFlags.Instance);

        return property?.GetValue(exception) is int value
            ? value
            : null;
    }

    private static string? GetStringProperty(
        Exception exception,
        string propertyName)
    {
        var property = exception.GetType().GetProperty(
            propertyName,
            BindingFlags.Public | BindingFlags.Instance);

        return property?.GetValue(exception) as string;
    }

    #endregion
}
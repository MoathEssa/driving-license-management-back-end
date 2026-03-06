using System.Net;
using System.Text.Json;
using DrivingLicenseManagementCenter.Application.Common.ApiResponse;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.API.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

        var (statusCode, response) = exception switch
        {
            ValidationException validationException => HandleValidationException(validationException),
            DbUpdateConcurrencyException => HandleConcurrencyException(),
            DbUpdateException dbUpdateException => HandleDbUpdateException(dbUpdateException),
            UnauthorizedAccessException => HandleUnauthorizedAccessException(),
            KeyNotFoundException keyNotFoundException => HandleKeyNotFoundException(keyNotFoundException),
            ArgumentException argumentException => HandleArgumentException(argumentException),
            InvalidOperationException invalidOperationException => HandleInvalidOperationException(invalidOperationException),
            _ => HandleUnknownException(exception)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleValidationException(
        ValidationException exception)
    {
        var errors = exception.Errors
            .Select(e => e.ErrorMessage)
            .ToList();

        return (HttpStatusCode.BadRequest, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.BadRequest,
            Succeeded = false,
            Message = "Validation Failed",
            Errors = errors
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleConcurrencyException()
    {
        return (HttpStatusCode.Conflict, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.Conflict,
            Succeeded = false,
            Message = "A concurrency conflict occurred. The record was modified by another user."
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleDbUpdateException(
        DbUpdateException exception)
    {
        var message = "A database error occurred.";
        var innerExceptionMessage = exception.InnerException?.Message ?? "";

        // Handle SQL unique constraint violations
        if (innerExceptionMessage.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase) ||
            innerExceptionMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
        {
            message = "A duplicate record with this information already exists.";
            return (HttpStatusCode.Conflict, new ApiResponse<object>
            {
                StatusCode = HttpStatusCode.Conflict,
                Succeeded = false,
                Message = message
            });
        }

        // Handle SQL foreign key violations or EF relationship constraint violations
        if (innerExceptionMessage.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) ||
            innerExceptionMessage.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase) ||
            innerExceptionMessage.Contains("relationship", StringComparison.OrdinalIgnoreCase) ||
            innerExceptionMessage.Contains("severed", StringComparison.OrdinalIgnoreCase) ||
            exception.Message.Contains("relationship", StringComparison.OrdinalIgnoreCase))
        {
            message = "Cannot delete or modify this record because it is associated with other data in the system. Delete or reassign the associated records first.";
            return (HttpStatusCode.BadRequest, new ApiResponse<object>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = message
            });
        }

        return (HttpStatusCode.InternalServerError, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.InternalServerError,
            Succeeded = false,
            Message = message
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleUnauthorizedAccessException()
    {
        return (HttpStatusCode.Unauthorized, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.Unauthorized,
            Succeeded = false,
            Message = "Unauthorized access."
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleKeyNotFoundException(
        KeyNotFoundException exception)
    {
        return (HttpStatusCode.NotFound, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.NotFound,
            Succeeded = false,
            Message = exception.Message
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleArgumentException(
        ArgumentException exception)
    {
        return (HttpStatusCode.BadRequest, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.BadRequest,
            Succeeded = false,
            Message = exception.Message
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleInvalidOperationException(
        InvalidOperationException exception)
    {
        return (HttpStatusCode.BadRequest, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.BadRequest,
            Succeeded = false,
            Message = exception.Message
        });
    }

    private static (HttpStatusCode, ApiResponse<object>) HandleUnknownException(
        Exception exception)
    {
        return (HttpStatusCode.InternalServerError, new ApiResponse<object>
        {
            StatusCode = HttpStatusCode.InternalServerError,
            Succeeded = false,
            Message = "An unexpected error occurred. Please try again later."
        });
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}

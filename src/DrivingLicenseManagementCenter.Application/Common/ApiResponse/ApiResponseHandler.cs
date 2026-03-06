using System.Net;

namespace DrivingLicenseManagementCenter.Application.Common.ApiResponse;

public static class ApiResponseHandler
{
    public static ApiResponse<T> Deleted<T>(string message = "Deleted Successfully")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.OK,
            Succeeded = true,
            Message = message
        };
    }

    public static ApiResponse<T> Success<T>(T data, object? meta = null, string message = "Operation Done Successfully")
    {
        return new ApiResponse<T>()
        {
            Data = data,
            StatusCode = HttpStatusCode.OK,
            Succeeded = true,
            Message = message,
            Meta = meta
        };
    }

    public static ApiResponse<T> Success<T>(string message = "Operation Done Successfully", object? meta = null)
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.OK,
            Succeeded = true,
            Message = message,
            Meta = meta
        };
    }

    public static ApiResponse<T> Unauthorized<T>(string message = "Unauthorized")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.Unauthorized,
            Succeeded = false,
            Message = message
        };
    }

    public static ApiResponse<T> Forbidden<T>(string message = "Forbidden")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.Forbidden,
            Succeeded = false,
            Message = message
        };
    }

    public static ApiResponse<T> BadRequest<T>(string message = "Bad Request")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.BadRequest,
            Succeeded = false,
            Message = message
        };
    }

    public static ApiResponse<T> BadRequest<T>(List<string> errors, string message = "Validation Failed")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.BadRequest,
            Succeeded = false,
            Message = message,
            Errors = errors
        };
    }

    public static ApiResponse<T> NotFound<T>(string message = "Not Found")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.NotFound,
            Succeeded = false,
            Message = message
        };
    }

    public static ApiResponse<T> Conflict<T>(string message = "Conflict")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.Conflict,
            Succeeded = false,
            Message = message
        };
    }

    public static ApiResponse<T> Created<T>(T entity, object? meta = null, string message = "Created Successfully")
    {
        return new ApiResponse<T>()
        {
            Data = entity,
            StatusCode = HttpStatusCode.Created,
            Succeeded = true,
            Message = message,
            Meta = meta
        };
    }

    public static ApiResponse<T> InternalServerError<T>(string message = "Internal Server Error")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.InternalServerError,
            Succeeded = false,
            Message = message
        };
    }

    public static ApiResponse<T> ServiceUnavailable<T>(string message = "Service Unavailable")
    {
        return new ApiResponse<T>()
        {
            StatusCode = HttpStatusCode.ServiceUnavailable,
            Succeeded = false,
            Message = message
        };
    }
}

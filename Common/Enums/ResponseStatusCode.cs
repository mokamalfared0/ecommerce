//بيرجع حالة الكود بتاع الريسبونس
namespace Common.Enums;

public enum ResponseStatusCode
{
    // Success codes (1xx-2xx)
    Success = 200,
    Created = 201,
    NoContent = 204,

    // Client error codes (4xx)
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404,
    Conflict = 409,
    ValidationError = 422,

    // Server error codes (5xx)
    InternalServerError = 500,
    ServiceUnavailable = 503,
}   
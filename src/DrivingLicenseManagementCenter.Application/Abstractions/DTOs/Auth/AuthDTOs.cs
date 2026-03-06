namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;

public record AuthResponse(
    int UserId,
    string Email,
    string FullName,
    IList<string> Roles);

public record AuthResultInternal(
    AuthResponse User,
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiration);

public record CurrentUserResponse(
    int UserId,
    string Email,
    string FullName,
    IList<string> Roles,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastLoginAt);

public record LoginResponse(
    AuthResponse User,
    string AccessToken);

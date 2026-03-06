namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Users;

public record UserDto(
    int UserId,
    int PersonId,
    string Email,
    string Role,
    string? FullName,
    string? PhoneNumber,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

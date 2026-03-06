namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;

public record DriverLicenseDto(
    int LicenseId,
    string ClassName,
    DateTime IssueDate,
    DateTime ExpirationDate,
    bool IsActive,
    int IssueReason,
    bool IsDetained,
    string? Notes,
    decimal PaidFees);

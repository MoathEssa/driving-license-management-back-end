namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;

public record LicenseDetailsDto(
    // License
    int LicenseId,
    int ApplicationId,
    bool IsActive,
    int IssueReason,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string? Notes,
    decimal PaidFees,
    // Driver
    int DriverId,
    DateTime DriverSince,
    // Person
    int PersonId,
    string FullName,
    string? NationalNo,
    DateOnly? DateOfBirth,
    int? Gender,
    string? Address,
    string? Phone,
    string? Email,
    string? ImagePath,
    string? Nationality,
    // License class
    string ClassName,
    string? ClassDescription,
    // Status
    bool IsDetained,
    // Audit
    string CreatedByUsername);

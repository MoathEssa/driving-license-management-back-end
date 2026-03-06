namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;

/// <summary>
/// Data returned when previewing a license before detaining it.
/// </summary>
public record DetainLicensePreviewDto(
    int LicenseId,
    bool IsActive,
    DateTime IssueDate,
    DateTime ExpirationDate,
    decimal LicensePaidFees,
    string? LicenseNotes,
    int DriverId,
    int PersonId,
    string FullName,
    string? NationalNo,
    string? ImagePath,
    string ClassName,
    string? CreatedByUsername);

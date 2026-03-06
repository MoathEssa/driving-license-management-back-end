namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;

public record DetainedLicenseViewDto(
    int DetainId,
    int LicenseId,
    DateTime DetainDate,
    decimal FineFees,
    bool IsReleased,
    DateTime? ReleaseDate,
    int? ReleaseApplicationId,
    int DriverId,
    int PersonId,
    string FullName,
    string? NationalNo,
    string? ImagePath,
    int LicenseApplicationId,
    string? ClassName,
    bool IsActive,
    DateTime IssueDate,
    DateTime ExpirationDate,
    decimal LicensePaidFees,
    string? CreatedByUsername,
    string? ReleasedByUsername);

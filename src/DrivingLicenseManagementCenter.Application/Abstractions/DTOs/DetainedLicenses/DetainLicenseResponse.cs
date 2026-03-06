namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;

public record DetainLicenseResponse(
    int DetainId,
    int LicenseId,
    DateTime DetainDate,
    decimal FineFees);

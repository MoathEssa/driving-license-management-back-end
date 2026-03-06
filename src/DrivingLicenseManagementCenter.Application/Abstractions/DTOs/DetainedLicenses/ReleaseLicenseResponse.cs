namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;

public record ReleaseLicenseResponse(
    int DetainId,
    int LicenseId,
    DateTime ReleaseDate,
    int ReleaseApplicationId);

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;

public record LicenseClassDto(
    int LicenseClassId,
    string ClassName,
    string? ClassDescription,
    byte MinimumAllowedAge,
    byte DefaultValidityLength,
    decimal ClassFees);

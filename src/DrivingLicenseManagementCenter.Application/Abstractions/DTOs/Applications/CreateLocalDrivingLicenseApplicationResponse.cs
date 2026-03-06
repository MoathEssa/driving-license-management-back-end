namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;

public record CreateLocalDrivingLicenseApplicationResponse(
    int ApplicationId,
    int LocalDrivingLicenseApplicationId,
    int PersonId,
    int LicenseClassId,
    string LicenseClassName,
    decimal PaidFees,
    DateTime ApplicationDate,
    string CreatedByUserName);

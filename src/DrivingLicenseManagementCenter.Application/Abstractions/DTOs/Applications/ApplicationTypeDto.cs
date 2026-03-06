namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;

public record ApplicationTypeDto(
    int ApplicationTypeId,
    string ApplicationTypeTitle,
    decimal ApplicationFees);

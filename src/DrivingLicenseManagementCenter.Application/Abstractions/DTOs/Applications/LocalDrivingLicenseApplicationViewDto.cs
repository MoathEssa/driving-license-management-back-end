using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;

public record LocalDrivingLicenseApplicationViewDto(
    int LocalDrivingLicenseApplicationId,
    int ApplicationId,
    string DrivingClass,
    string? NationalNo,
    string FullName,
    int PassedTests,
    ApplicationStatus Status);

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;

/// <summary>
/// Full details for a Local Driving License Application, used in
/// test-appointment and issue-license dialogs.
/// </summary>
public record LocalDrivingLicenseApplicationDetailsDto(
    int LocalDrivingLicenseApplicationId,
    int ApplicationId,
    string ClassName,
    string FullName,
    int ApplicationStatus,
    int PassedTests);

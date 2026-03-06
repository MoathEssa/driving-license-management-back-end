namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;

public record IssueLicenseResponse(
    int LicenseId,
    int ApplicationId,
    int DriverId,
    int LicenseClassId,
    string ClassName,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string? Notes);

using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Keyless entity mapped to the database view
/// dbo.vw_LocalDrivingLicenseApplicationsWithPassedTests.
/// </summary>
public class LocalDrivingLicenseApplicationView
{
    public int LocalDrivingLicenseApplicationId { get; set; }
    public int ApplicationId { get; set; }
    public required string DrivingClass { get; set; }
    public string? NationalNo { get; set; }
    public required string FullName { get; set; }
    public int PassedTests { get; set; }
    public ApplicationStatus Status { get; set; }
}

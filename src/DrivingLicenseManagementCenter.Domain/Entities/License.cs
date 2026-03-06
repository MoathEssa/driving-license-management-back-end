using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class License
{
    public int LicenseId { get; set; }

    // FK
    public int ApplicationId { get; set; }
    public int DriverId { get; set; }
    public int LicenseClassId { get; set; }
    public int CreatedByUserId { get; set; }

    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string? Notes { get; set; }
    public decimal PaidFees { get; set; }
    public bool IsActive { get; set; } = true;
    public IssueReason IssueReason { get; set; }

    // Navigation
    public Application Application { get; set; } = null!;
    public Driver Driver { get; set; } = null!;
    public LicenseClass LicenseClass { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public ICollection<DetainedLicense> DetainedLicenses { get; set; } = [];
}

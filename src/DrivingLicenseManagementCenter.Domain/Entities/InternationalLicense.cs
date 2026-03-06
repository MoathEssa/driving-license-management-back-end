using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class InternationalLicense
{
    public int InternationalLicenseId { get; set; }

    // FK
    public int ApplicationId { get; set; }
    public int LocalLicenseId { get; set; }
    public int CreatedByUserId { get; set; }

    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal PaidFees { get; set; }

    // Navigation
    public Application Application { get; set; } = null!;
    public License LocalLicense { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
}

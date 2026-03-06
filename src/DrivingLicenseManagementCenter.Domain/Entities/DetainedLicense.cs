using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class DetainedLicense
{
    public int DetainId { get; set; }

    // FK
    public int LicenseId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? ReleasedByUserId { get; set; }
    public int? ReleaseApplicationId { get; set; }

    public DateTime DetainDate { get; set; }
    public decimal FineFees { get; set; }
    public bool IsReleased { get; set; }
    public DateTime? ReleaseDate { get; set; }

    // Navigation
    public License License { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public ApplicationUser? ReleasedByUser { get; set; }
    public Application? ReleaseApplication { get; set; }
}

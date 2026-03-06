namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Keyless entity mapped to the database view dbo.vw_DetainedLicenseDetails.
/// Joins DetainedLicenses → vw_LicenseDetails → AspNetUsers for a flat read model.
/// </summary>
public class DetainedLicenseView
{
    // ── Detain Record ─────────────────────────────────────────────────────
    public int DetainId { get; set; }
    public int LicenseId { get; set; }
    public DateTime DetainDate { get; set; }
    public decimal FineFees { get; set; }
    public bool IsReleased { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public int? ReleaseApplicationId { get; set; }

    // ── Driver / Person (from vw_LicenseDetails) ──────────────────────────
    public int DriverId { get; set; }
    public int PersonId { get; set; }
    public required string FullName { get; set; }
    public string? NationalNo { get; set; }
    public string? ImagePath { get; set; }

    // ── License info ──────────────────────────────────────────────────────
    /// <summary>The ApplicationId used to issue the license (for LicenseDetailsDialog).</summary>
    public int LicenseApplicationId { get; set; }
    public string? ClassName { get; set; }
    public bool IsActive { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public decimal LicensePaidFees { get; set; }

    // ── Auditing ──────────────────────────────────────────────────────────
    public string? CreatedByUsername { get; set; }
    public string? ReleasedByUsername { get; set; }
}

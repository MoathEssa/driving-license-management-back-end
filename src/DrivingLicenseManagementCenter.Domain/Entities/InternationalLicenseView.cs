namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Keyless entity mapped to the database view dbo.vw_InternationalLicenseDetails.
/// Joins InternationalLicenses → vw_LicenseDetails → AspNetUsers for a flat read model.
/// </summary>
public class InternationalLicenseView
{
    // ── International License ─────────────────────────────────────────────
    public int InternationalLicenseId { get; set; }
    public int ApplicationId { get; set; }
    public int LocalLicenseId { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool IsActive { get; set; }
    public decimal PaidFees { get; set; }

    // ── Local License ─────────────────────────────────────────────────────
    /// <summary>The ApplicationId that was used to issue the LOCAL license (used by LicenseDetailsDialog).</summary>
    public int LocalApplicationId { get; set; }

    // ── Driver / Person (from vw_LicenseDetails) ──────────────────────────
    public int DriverId { get; set; }
    public required string FullName { get; set; }
    public string? NationalNo { get; set; }
    public string? ImagePath { get; set; }
    public string? LocalLicenseClass { get; set; }
    public bool IsDetained { get; set; }

    // ── Created-by user ───────────────────────────────────────────────────
    public string? CreatedByUsername { get; set; }
}

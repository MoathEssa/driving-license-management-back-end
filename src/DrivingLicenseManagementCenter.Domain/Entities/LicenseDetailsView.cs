using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Keyless entity mapped to the database view dbo.vw_LicenseDetails.
/// Provides full license + driver + person info without multiple EF includes.
/// </summary>
public class LicenseDetailsView
{
    // ── License ───────────────────────────────────────────────────────────
    public int LicenseId { get; set; }
    public int ApplicationId { get; set; }
    public decimal LicensePaidFees { get; set; }
    public bool IsActive { get; set; }
    public IssueReason IssueReason { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string? LicenseNotes { get; set; }

    // ── Driver ────────────────────────────────────────────────────────────
    public int DriverId { get; set; }
    public DateTime DriverSince { get; set; }

    // ── Person ────────────────────────────────────────────────────────────
    public int PersonId { get; set; }
    public string? NationalNo { get; set; }
    public required string FullName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public byte? Gender { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? ImagePath { get; set; }
    public string? Nationality { get; set; }

    // ── License Class ─────────────────────────────────────────────────────
    public required string ClassName { get; set; }
    public string? ClassDescription { get; set; }

    // ── Status ────────────────────────────────────────────────────────────
    public bool IsDetained { get; set; }

    // ── Auditing ──────────────────────────────────────────────────────────
    public required string CreatedByUsername { get; set; }
}

namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Keyless entity mapped to the database view dbo.vw_DriverDetails.
/// Provides driver + person info in a single query without EF includes.
/// </summary>
public class DriverView
{
    public int DriverId { get; set; }
    public int PersonId { get; set; }
    public DateTime CreatedDate { get; set; }

    // ── Person ────────────────────────────────────────────────────────────
    public required string FullName { get; set; }
    public string? NationalNo { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public byte? Gender { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? ImagePath { get; set; }
    public string? Nationality { get; set; }
}

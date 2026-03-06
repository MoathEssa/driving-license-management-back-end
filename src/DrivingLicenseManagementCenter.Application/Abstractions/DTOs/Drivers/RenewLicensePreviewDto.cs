using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;

/// <summary>
/// Returned by GetLicenseForRenewalQuery — full driver/license info
/// plus computed renewal preview fields.
/// </summary>
public record RenewLicensePreviewDto(
    // ── Existing License ─────────────────────────────────────────────────
    int LicenseId,
    int ApplicationId,
    bool IsActive,
    IssueReason IssueReason,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string? LicenseNotes,
    decimal LicensePaidFees,

    // ── Driver / Person ──────────────────────────────────────────────────
    int DriverId,
    int PersonId,
    string FullName,
    string? NationalNo,
    DateOnly? DateOfBirth,
    byte? Gender,
    string? Address,
    string? Phone,
    string? Email,
    string? ImagePath,
    string? Nationality,
    bool IsDetained,

    // ── License Class ────────────────────────────────────────────────────
    int LicenseClassId,
    string ClassName,
    string? ClassDescription,
    string CreatedByUsername,

    // ── Renewal Preview ──────────────────────────────────────────────────
    decimal ApplicationFees,
    decimal LicenseFees,
    decimal TotalFees,
    DateTime NewIssueDate,
    DateTime NewExpirationDate);

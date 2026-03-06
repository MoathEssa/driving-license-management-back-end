using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;

public record ReplaceLicensePreviewDto(
    int LicenseId,
    int ApplicationId,
    bool IsActive,
    IssueReason IssueReason,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string? LicenseNotes,
    decimal LicensePaidFees,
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
    int LicenseClassId,
    string ClassName,
    string? ClassDescription,
    string CreatedByUsername,
    decimal ApplicationFees,
    decimal LicenseFees,
    decimal TotalFees,
    DateTime NewIssueDate,
    DateTime NewExpirationDate);

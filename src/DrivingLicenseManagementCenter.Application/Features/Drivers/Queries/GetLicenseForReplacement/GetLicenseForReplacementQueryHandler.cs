using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseForReplacement;

public class GetLicenseForReplacementQueryHandler(
    ILicenseRepository licenseRepository,
    IApplicationTypeRepository applicationTypeRepository)
    : IRequestHandler<GetLicenseForReplacementQuery, Result<ReplaceLicensePreviewDto>>
{
    public async Task<Result<ReplaceLicensePreviewDto>> Handle(
        GetLicenseForReplacementQuery request,
        CancellationToken cancellationToken)
    {
        // ── 1. Load license with navigation props ──────────────────────────
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LicenseId, cancellationToken);

        if (license is null)
            return Result<ReplaceLicensePreviewDto>.NotFound("License", request.LicenseId);

        // ── 2. Must be active ─────────────────────────────────────────────
        if (!license.IsActive)
            return Result<ReplaceLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_NOT_ACTIVE",
                    "License is not active.");

        // ── 3. Must not be expired ────────────────────────────────────────
        if (license.ExpirationDate < DateTime.UtcNow)
            return Result<ReplaceLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_EXPIRED",
                    "License has expired and cannot be replaced.");

        // ── 4. Must not be detained ───────────────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<ReplaceLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_DETAINED",
                    "Cannot replace a detained license.");

        // ── 5. Load flat view for response ────────────────────────────────
        var v = await licenseRepository.GetViewByIdAsync(request.LicenseId, cancellationToken);

        if (v is null)
            return Result<ReplaceLicensePreviewDto>.NotFound("License", request.LicenseId);

        // ── 6. Load application type for fees ─────────────────────────────
        var appType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.ReplacementLicense, cancellationToken);

        if (appType is null)
            return Result<ReplaceLicensePreviewDto>
                .NotFound("ApplicationType", ApplicationTypeConstants.ReplacementLicense);

        // ── 7. Compute new dates and fees ─────────────────────────────────
        var now = DateTime.UtcNow;
        var newExpiry = now.AddYears(license.LicenseClass.DefaultValidityLength);
        decimal licenseFees = license.LicenseClass.ClassFees;
        decimal applicationFees = appType.ApplicationFees;

        return Result<ReplaceLicensePreviewDto>.Success(new ReplaceLicensePreviewDto(
            v.LicenseId,
            v.ApplicationId,
            v.IsActive,
            v.IssueReason,
            v.IssueDate,
            v.ExpirationDate,
            v.LicenseNotes,
            v.LicensePaidFees,
            v.DriverId,
            v.PersonId,
            v.FullName,
            v.NationalNo,
            v.DateOfBirth,
            v.Gender,
            v.Address,
            v.Phone,
            v.Email,
            v.ImagePath,
            v.Nationality,
            v.IsDetained,
            license.LicenseClassId,
            v.ClassName,
            v.ClassDescription,
            v.CreatedByUsername,
            applicationFees,
            licenseFees,
            applicationFees + licenseFees,
            now,
            newExpiry));
    }
}

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseForRenewal;

public class GetLicenseForRenewalQueryHandler(
    ILicenseRepository licenseRepository,
    IApplicationTypeRepository applicationTypeRepository)
    : IRequestHandler<GetLicenseForRenewalQuery, Result<RenewLicensePreviewDto>>
{
    public async Task<Result<RenewLicensePreviewDto>> Handle(
        GetLicenseForRenewalQuery request,
        CancellationToken cancellationToken)
    {
        // ── 1. Load license with navigation props (for validation + class data) ─
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LicenseId, cancellationToken);

        if (license is null)
            return Result<RenewLicensePreviewDto>.NotFound("License", request.LicenseId);

        // ── 2. Must be active ─────────────────────────────────────────────
        if (!license.IsActive)
            return Result<RenewLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_NOT_ACTIVE",
                    "License is not active.");

        // ── 3. Must be expired ────────────────────────────────────────────
        if (license.ExpirationDate >= DateTime.UtcNow)
            return Result<RenewLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_NOT_EXPIRED",
                    "License has not expired yet and cannot be renewed.");

        // ── 4. Must not be detained ───────────────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<RenewLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_DETAINED",
                    "Cannot renew a detained license.");

        // ── 5. Load view for full flat data ───────────────────────────────
        var v = await licenseRepository.GetViewByIdAsync(request.LicenseId, cancellationToken);

        if (v is null)
            return Result<RenewLicensePreviewDto>.NotFound("License", request.LicenseId);

        // ── 6. Load application type for fees ─────────────────────────────
        var appType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.RenewDrivingLicense, cancellationToken);

        if (appType is null)
            return Result<RenewLicensePreviewDto>
                .NotFound("ApplicationType", ApplicationTypeConstants.RenewDrivingLicense);

        // ── 7. Compute renewal dates and fees ─────────────────────────────
        var now = DateTime.UtcNow;
        var newExpiry = now.AddYears(license.LicenseClass.DefaultValidityLength);
        decimal licenseFees = license.LicenseClass.ClassFees;
        decimal applicationFees = appType.ApplicationFees;
        decimal totalFees = applicationFees + licenseFees;

        return Result<RenewLicensePreviewDto>.Success(new RenewLicensePreviewDto(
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
            totalFees,
            now,
            newExpiry));
    }
}

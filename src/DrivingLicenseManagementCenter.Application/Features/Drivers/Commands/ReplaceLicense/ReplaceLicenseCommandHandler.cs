using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.ReplaceLicense;

public class ReplaceLicenseCommandHandler(
    ILicenseRepository licenseRepository,
    IApplicationRepository applicationRepository,
    IApplicationTypeRepository applicationTypeRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<ReplaceLicenseCommand, Result<ReplaceLicenseResponse>>
{
    public async Task<Result<ReplaceLicenseResponse>> Handle(
        ReplaceLicenseCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Validate reason type ───────────────────────────────────────
        if (request.ReasonType != 1 && request.ReasonType != 2)
            return Result<ReplaceLicenseResponse>
                .BusinessRuleViolation("INVALID_REASON_TYPE",
                    "ReasonType must be 1 (Damaged) or 2 (Lost).");

        var issueReason = request.ReasonType == 1
            ? IssueReason.ReplacementForDamaged
            : IssueReason.ReplacementForLost;

        // ── 2. Load license with all nav props ─────────────────────────────
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LicenseId, cancellationToken);

        if (license is null)
            return Result<ReplaceLicenseResponse>.NotFound("License", request.LicenseId);

        // ── 3. Validate: Active ───────────────────────────────────────────
        if (!license.IsActive)
            return Result<ReplaceLicenseResponse>
                .BusinessRuleViolation("LICENSE_NOT_ACTIVE",
                    "License is not active.");

        // ── 4. Validate: Not expired ──────────────────────────────────────
        if (license.ExpirationDate < DateTime.UtcNow)
            return Result<ReplaceLicenseResponse>
                .BusinessRuleViolation("LICENSE_EXPIRED",
                    "License has expired and cannot be replaced.");

        // ── 5. Validate: Not detained ─────────────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<ReplaceLicenseResponse>
                .BusinessRuleViolation("LICENSE_DETAINED",
                    "Cannot replace a detained license.");

        // ── 6. Load application type for fees ─────────────────────────────
        var appType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.ReplacementLicense, cancellationToken);

        if (appType is null)
            return Result<ReplaceLicenseResponse>
                .NotFound("ApplicationType", ApplicationTypeConstants.ReplacementLicense);

        // ── 7. Open transaction ───────────────────────────────────────────
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;

        // ── 8. Deactivate old license ─────────────────────────────────────
        license.IsActive = false;

        // ── 9. Create replacement application ─────────────────────────────
        var newApp = new ApplicationEntity
        {
            ApplicantPersonId = license.Driver.PersonId,
            ApplicationTypeId = ApplicationTypeConstants.ReplacementLicense,
            CreatedByUserId = userId,
            ApplicationDate = now,
            LastStatusDate = now,
            ApplicationStatus = ApplicationStatus.Completed,
            PaidFees = appType.ApplicationFees,
        };

        await applicationRepository.AddAsync(newApp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // ── 10. Create new replacement license ────────────────────────────
        var newLicense = new License
        {
            ApplicationId = newApp.ApplicationId,
            DriverId = license.DriverId,
            LicenseClassId = license.LicenseClassId,
            CreatedByUserId = userId,
            IssueDate = now,
            ExpirationDate = now.AddYears(license.LicenseClass.DefaultValidityLength),
            Notes = request.Notes,
            PaidFees = license.LicenseClass.ClassFees,
            IsActive = true,
            IssueReason = issueReason,
        };

        await licenseRepository.AddAsync(newLicense, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return Result<ReplaceLicenseResponse>.Success(
            new ReplaceLicenseResponse(
                newLicense.LicenseId,
                newApp.ApplicationId,
                license.LicenseId,
                newLicense.IssueDate,
                newLicense.ExpirationDate,
                appType.ApplicationFees + license.LicenseClass.ClassFees),
            "License replacement issued successfully.");
    }
}

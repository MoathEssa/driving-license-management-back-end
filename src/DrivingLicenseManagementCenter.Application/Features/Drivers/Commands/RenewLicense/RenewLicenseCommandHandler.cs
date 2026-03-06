using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.RenewLicense;

public class RenewLicenseCommandHandler(
    ILicenseRepository licenseRepository,
    IApplicationRepository applicationRepository,
    IApplicationTypeRepository applicationTypeRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<RenewLicenseCommand, Result<RenewLicenseResponse>>
{
    public async Task<Result<RenewLicenseResponse>> Handle(
        RenewLicenseCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Load license with all nav props ─────────────────────────────
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LicenseId, cancellationToken);

        if (license is null)
            return Result<RenewLicenseResponse>.NotFound("License", request.LicenseId);

        // ── 2. Validate: Active ───────────────────────────────────────────
        if (!license.IsActive)
            return Result<RenewLicenseResponse>
                .BusinessRuleViolation("LICENSE_NOT_ACTIVE",
                    "License is not active.");

        // ── 3. Validate: Expired ──────────────────────────────────────────
        if (license.ExpirationDate >= DateTime.UtcNow)
            return Result<RenewLicenseResponse>
                .BusinessRuleViolation("LICENSE_NOT_EXPIRED",
                    "License has not expired yet and cannot be renewed.");

        // ── 4. Validate: Not detained ─────────────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<RenewLicenseResponse>
                .BusinessRuleViolation("LICENSE_DETAINED",
                    "Cannot renew a detained license.");

        // ── 5. Load application type for fees ─────────────────────────────
        var appType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.RenewDrivingLicense, cancellationToken);

        if (appType is null)
            return Result<RenewLicenseResponse>
                .NotFound("ApplicationType", ApplicationTypeConstants.RenewDrivingLicense);

        // ── 6. Open transaction ───────────────────────────────────────────
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;

        // ── 7. Deactivate old license ─────────────────────────────────────
        license.IsActive = false;

        // ── 8. Create renewal application ─────────────────────────────────
        var newApp = new ApplicationEntity
        {
            ApplicantPersonId = license.Driver.PersonId,
            ApplicationTypeId = ApplicationTypeConstants.RenewDrivingLicense,
            CreatedByUserId = userId,
            ApplicationDate = now,
            LastStatusDate = now,
            ApplicationStatus = ApplicationStatus.Completed,
            PaidFees = appType.ApplicationFees,
        };

        await applicationRepository.AddAsync(newApp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // ── 9. Create new license ─────────────────────────────────────────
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
            IssueReason = IssueReason.Renew,
        };

        await licenseRepository.AddAsync(newLicense, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return Result<RenewLicenseResponse>.Success(
            new RenewLicenseResponse(
                newLicense.LicenseId,
                newApp.ApplicationId,
                license.LicenseId,
                newLicense.IssueDate,
                newLicense.ExpirationDate,
                appType.ApplicationFees + license.LicenseClass.ClassFees),
            "License renewed successfully.");
    }
}

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Commands.ReleaseLicense;

public class ReleaseLicenseCommandHandler(
    IDetainedLicenseRepository detainedLicenseRepository,
    IApplicationRepository applicationRepository,
    IApplicationTypeRepository applicationTypeRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<ReleaseLicenseCommand, Result<ReleaseLicenseResponse>>
{
    public async Task<Result<ReleaseLicenseResponse>> Handle(
        ReleaseLicenseCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Load detained license with details ─────────────────────────
        var detain = await detainedLicenseRepository.GetByIdWithDetailsAsync(
            request.DetainId, cancellationToken);

        if (detain is null)
            return Result<ReleaseLicenseResponse>.NotFound("DetainedLicense", request.DetainId);

        // ── 2. Must not already be released ───────────────────────────────
        if (detain.IsReleased)
            return Result<ReleaseLicenseResponse>
                .BusinessRuleViolation("LICENSE_ALREADY_RELEASED",
                    "License has already been released.");

        // ── 3. Load application type for fees ─────────────────────────────
        var appType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.ReleaseDetainedLicense, cancellationToken);

        if (appType is null)
            return Result<ReleaseLicenseResponse>
                .NotFound("ApplicationType", ApplicationTypeConstants.ReleaseDetainedLicense);

        var now = DateTime.UtcNow;

        // ── 4. Begin transaction ──────────────────────────────────────────
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        // ── 5. Create release application ─────────────────────────────────
        var newApp = new ApplicationEntity
        {
            ApplicantPersonId = detain.License.Driver.PersonId,
            ApplicationTypeId = ApplicationTypeConstants.ReleaseDetainedLicense,
            CreatedByUserId = userId,
            ApplicationDate = now,
            LastStatusDate = now,
            ApplicationStatus = ApplicationStatus.Completed,
            PaidFees = appType.ApplicationFees,
        };

        await applicationRepository.AddAsync(newApp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // ── 6. Update detained license record ─────────────────────────────
        detain.IsReleased = true;
        detain.ReleaseDate = now;
        detain.ReleasedByUserId = userId;
        detain.ReleaseApplicationId = newApp.ApplicationId;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return Result<ReleaseLicenseResponse>.Success(
            new ReleaseLicenseResponse(
                detain.DetainId,
                detain.LicenseId,
                detain.ReleaseDate!.Value,
                newApp.ApplicationId),
            "License released successfully.");
    }
}

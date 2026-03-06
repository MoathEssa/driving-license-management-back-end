using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.International.Commands.IssueInternationalLicense;

public class IssueInternationalLicenseCommandHandler(
    ILicenseRepository licenseRepository,
    IApplicationRepository applicationRepository,
    IApplicationTypeRepository applicationTypeRepository,
    IInternationalLicenseRepository internationalLicenseRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<IssueInternationalLicenseCommand, Result<IssueInternationalLicenseResponse>>
{
    public async Task<Result<IssueInternationalLicenseResponse>> Handle(
        IssueInternationalLicenseCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Load the local license (with all nav props for validation) ─
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LocalLicenseId, cancellationToken);

        if (license is null)
            return Result<IssueInternationalLicenseResponse>
                .NotFound("License", request.LocalLicenseId);

        // ── 2. Validate: Class 3 ──────────────────────────────────────────
        if (license.LicenseClassId != LicenseClassConstants.RegularCar)
            return Result<IssueInternationalLicenseResponse>
                .BusinessRuleViolation("WRONG_LICENSE_CLASS",
                    "Only Class 3 (regular car) licenses are eligible for an international license.");

        // ── 3. Validate: Active ───────────────────────────────────────────
        if (!license.IsActive)
            return Result<IssueInternationalLicenseResponse>
                .BusinessRuleViolation("LICENSE_INACTIVE",
                    "The local license must be active to issue an international license.");

        // ── 4. Validate: Not expired ──────────────────────────────────────
        if (license.ExpirationDate < DateTime.UtcNow)
            return Result<IssueInternationalLicenseResponse>
                .BusinessRuleViolation("LICENSE_EXPIRED",
                    "The local license is expired and cannot be used for an international license.");

        // ── 5. Validate: Not detained ─────────────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<IssueInternationalLicenseResponse>
                .BusinessRuleViolation("LICENSE_DETAINED",
                    "The local license is currently detained.");

        // ── 6. Validate: No existing active international license ──────────
        bool hasActiveInternational = await internationalLicenseRepository
            .HasActiveByDriverIdAsync(license.DriverId, cancellationToken);

        if (hasActiveInternational)
            return Result<IssueInternationalLicenseResponse>
                .BusinessRuleViolation("INTERNATIONAL_ALREADY_EXISTS",
                    "The driver already has an active international license.");

        // ── 7. Load ApplicationType for fees ──────────────────────────────
        var appType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.NewInternationalLicense, cancellationToken);

        if (appType is null)
            return Result<IssueInternationalLicenseResponse>
                .NotFound("ApplicationType", ApplicationTypeConstants.NewInternationalLicense);

        // ── 8. Create Application + InternationalLicense in a transaction ─
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;

        var application = new ApplicationEntity
        {
            ApplicantPersonId = license.Driver.PersonId,
            ApplicationTypeId = ApplicationTypeConstants.NewInternationalLicense,
            CreatedByUserId = userId,
            ApplicationDate = now,
            LastStatusDate = now,
            ApplicationStatus = ApplicationStatus.Completed,
            PaidFees = appType.ApplicationFees,
        };

        await applicationRepository.AddAsync(application, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var internationalLicense = new InternationalLicense
        {
            ApplicationId = application.ApplicationId,
            LocalLicenseId = request.LocalLicenseId,
            CreatedByUserId = userId,
            IssueDate = now,
            ExpirationDate = now.AddYears(1),
            IsActive = true,
            PaidFees = appType.ApplicationFees,
        };

        await internationalLicenseRepository.AddAsync(internationalLicense, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        var driverFullName = $"{license.Driver.Person.FirstName} {license.Driver.Person.LastName}".Trim();

        return Result<IssueInternationalLicenseResponse>.Success(
            new IssueInternationalLicenseResponse(
                internationalLicense.InternationalLicenseId,
                application.ApplicationId,
                request.LocalLicenseId,
                driverFullName,
                internationalLicense.IssueDate,
                internationalLicense.ExpirationDate,
                internationalLicense.PaidFees,
                internationalLicense.IsActive),
            "International license issued successfully.");
    }
}

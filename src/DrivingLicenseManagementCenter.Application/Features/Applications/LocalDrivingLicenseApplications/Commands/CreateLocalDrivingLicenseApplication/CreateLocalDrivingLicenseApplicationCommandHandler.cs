using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Commands.CreateLocalDrivingLicenseApplication;

public class CreateLocalDrivingLicenseApplicationCommandHandler(
    IPersonRepository personRepository,
    ILicenseClassRepository licenseClassRepository,
    IApplicationTypeRepository applicationTypeRepository,
    ILocalDrivingLicenseApplicationRepository ldlaRepository,
    IApplicationUserRepository userRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<CreateLocalDrivingLicenseApplicationCommand,
        Result<CreateLocalDrivingLicenseApplicationResponse>>
{
    public async Task<Result<CreateLocalDrivingLicenseApplicationResponse>> Handle(
        CreateLocalDrivingLicenseApplicationCommand request,
        CancellationToken cancellationToken)
    {

        int createdByUserId = currentUserService.UserId!.Value;

        // ── 2. Validate person exists ──────────────────────────────────────
        var person = await personRepository.GetByIdAsync(request.PersonId, cancellationToken);
        if (person is null)
            return Result<CreateLocalDrivingLicenseApplicationResponse>
                .NotFound("Person", request.PersonId);

        // ── 3. Validate license class exists ──────────────────────────────
        var licenseClass = await licenseClassRepository.GetByIdAsync(
            request.LicenseClassId, cancellationToken);

        if (licenseClass is null)
            return Result<CreateLocalDrivingLicenseApplicationResponse>
                .NotFound("LicenseClass", request.LicenseClassId);

        // ── 4. Business rule: no active/completed LDLA for same person+class ──
        bool hasDuplicate = await ldlaRepository.HasActiveApplicationForPersonAsync(
            request.PersonId, request.LicenseClassId, cancellationToken);

        if (hasDuplicate)
            return Result<CreateLocalDrivingLicenseApplicationResponse>
                .BusinessRuleViolation(
                    "DUPLICATE_ACTIVE_APPLICATION",
                    $"Person already has an active or completed application for license class " +
                    $"'{licenseClass.ClassName}'. A new application can only be created after " +
                    $"the existing one is cancelled.");

        // ── 5. Look up ApplicationType for "New Local Driving License" ────
        var applicationType = await applicationTypeRepository.GetByIdAsync(
            ApplicationTypeConstants.NewLocalDrivingLicense, cancellationToken);
       
        if (applicationType is null)
            return Result<CreateLocalDrivingLicenseApplicationResponse>
                .NotFound(
                    "ApplicationType",
                    ApplicationTypeConstants.NewLocalDrivingLicense);

        // ── 6. Get the user record for the response ────────────────────────
        var createdByUser = await userRepository.GetByIdAsync(createdByUserId, cancellationToken);
        if (createdByUser is null)
            return Result<CreateLocalDrivingLicenseApplicationResponse>.Unauthorized();

        // ── 7. Create Application + LDLA ───────────────────────────────────
        var now = DateTime.UtcNow;

        var application = new ApplicationEntity
        {
            ApplicantPersonId   = request.PersonId,
            ApplicationTypeId   = applicationType.ApplicationTypeId,
            CreatedByUserId     = createdByUserId,
            ApplicationDate     = now,
            LastStatusDate      = now,
            ApplicationStatus   = ApplicationStatus.New,
            PaidFees            = licenseClass.ClassFees,
        };

        var ldla = new LocalDrivingLicenseApplication
        {
            LicenseClassId = request.LicenseClassId,
            Application    = application,   // EF will fix FK automatically
        };

        await ldlaRepository.AddAsync(ldla, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateLocalDrivingLicenseApplicationResponse>.Success(
            new CreateLocalDrivingLicenseApplicationResponse(
                application.ApplicationId,
                ldla.LocalDrivingLicenseApplicationId,
                request.PersonId,
                request.LicenseClassId,
                licenseClass.ClassName,
                licenseClass.ClassFees,
                now,
                createdByUser.UserName ?? createdByUser.Email ?? "Unknown"),
            "Local driving license application created successfully.");
    }
}

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.IssueLicenseFirstTime;

public class IssueLicenseFirstTimeCommandHandler(
    ILocalDrivingLicenseApplicationRepository ldlaRepository,
    ITestAppointmentRepository testAppointmentRepository,
    IDriverRepository driverRepository,
    ILicenseRepository licenseRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<IssueLicenseFirstTimeCommand, Result<IssueLicenseResponse>>
{
    public async Task<Result<IssueLicenseResponse>> Handle(
        IssueLicenseFirstTimeCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Load LDLA with details ──────────────────────────────────────
        var ldla = await ldlaRepository.GetByIdWithDetailsAsync(
            request.LocalDrivingLicenseApplicationId, cancellationToken);

        if (ldla is null)
            return Result<IssueLicenseResponse>
                .NotFound("LocalDrivingLicenseApplication", request.LocalDrivingLicenseApplicationId);

        // ── 2. Application must still be New ───────────────────────────────
        if (ldla.Application.ApplicationStatus != ApplicationStatus.New)
            return Result<IssueLicenseResponse>
                .BusinessRuleViolation("APPLICATION_NOT_NEW",
                    "A license can only be issued for applications with status 'New'.");

        // ── 3. All 3 tests must be passed ──────────────────────────────────
        foreach (var testTypeId in new[]
                 {
                     TestTypeConstants.Vision,
                     TestTypeConstants.Written,
                     TestTypeConstants.Practical
                 })
        {
            bool passed = await testAppointmentRepository.HasPassedTestAsync(
                request.LocalDrivingLicenseApplicationId, testTypeId, cancellationToken);

            if (!passed)
                return Result<IssueLicenseResponse>
                    .BusinessRuleViolation("TESTS_NOT_COMPLETE",
                        "All three tests (Vision, Written, Practical) must be passed before issuing a license.");
        }

        // ── 4. Check for existing active license for same driver+class ─────
        int personId = ldla.Application.ApplicantPersonId;
        var driver = await driverRepository.GetByPersonIdAsync(personId, cancellationToken);

        if (driver is not null)
        {
            var existingLicense = await licenseRepository.GetActiveByDriverAndClassAsync(
                driver.DriverId, ldla.LicenseClassId, cancellationToken);

            if (existingLicense is not null)
                return Result<IssueLicenseResponse>
                    .BusinessRuleViolation("LICENSE_ALREADY_EXISTS",
                        "The applicant already has an active license for this license class.");
        }

        // ── 5. Create driver if not exists ─────────────────────────────────
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        if (driver is null)
        {
            driver = new Driver
            {
                PersonId = personId,
                CreatedByUserId = userId,
                CreatedDate = DateTime.UtcNow,
            };
            await driverRepository.AddAsync(driver, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // ── 6. Create the license ──────────────────────────────────────────
        var now = DateTime.UtcNow;
        var license = new License
        {
            ApplicationId = ldla.ApplicationId,
            DriverId = driver.DriverId,
            LicenseClassId = ldla.LicenseClassId,
            CreatedByUserId = userId,
            IssueDate = now,
            ExpirationDate = now.AddYears(ldla.LicenseClass.DefaultValidityLength),
            Notes = request.Notes,
            PaidFees = ldla.LicenseClass.ClassFees,
            IsActive = true,
            IssueReason = IssueReason.FirstTime,
        };

        await licenseRepository.AddAsync(license, cancellationToken);

        // ── 7. Mark application as completed ───────────────────────────────
        ldla.Application.ApplicationStatus = ApplicationStatus.Completed;
        ldla.Application.LastStatusDate = now;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return Result<IssueLicenseResponse>.Success(
            new IssueLicenseResponse(
                license.LicenseId,
                license.ApplicationId,
                license.DriverId,
                license.LicenseClassId,
                ldla.LicenseClass.ClassName,
                license.IssueDate,
                license.ExpirationDate,
                license.Notes),
            "Driving license issued successfully.");
    }
}

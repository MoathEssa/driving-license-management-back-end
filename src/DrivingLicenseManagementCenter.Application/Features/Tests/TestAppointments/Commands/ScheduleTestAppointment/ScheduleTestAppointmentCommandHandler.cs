using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Commands.ScheduleTestAppointment;

public class ScheduleTestAppointmentCommandHandler(
    ILocalDrivingLicenseApplicationRepository ldlaRepository,
    ITestAppointmentRepository testAppointmentRepository,
    ITestTypeRepository testTypeRepository,
    IApplicationTypeRepository applicationTypeRepository,
    IApplicationRepository applicationRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<ScheduleTestAppointmentCommand, Result<ScheduleTestAppointmentResponse>>
{
    public async Task<Result<ScheduleTestAppointmentResponse>> Handle(
        ScheduleTestAppointmentCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Validate LDLA exists ────────────────────────────────────────
        var ldla = await ldlaRepository.GetByIdWithDetailsAsync(
            request.LocalDrivingLicenseApplicationId, cancellationToken);

        if (ldla is null)
            return Result<ScheduleTestAppointmentResponse>
                .NotFound("LocalDrivingLicenseApplication", request.LocalDrivingLicenseApplicationId);

        // ── 2. Application must be New ─────────────────────────────────────
        if (ldla.Application.ApplicationStatus != ApplicationStatus.New)
            return Result<ScheduleTestAppointmentResponse>
                .BusinessRuleViolation("APPLICATION_NOT_NEW",
                    "Tests can only be scheduled for applications with status 'New'.");

        // ── 3. Validate test type ──────────────────────────────────────────
        var testType = await testTypeRepository.GetByIdAsync(request.TestTypeId, cancellationToken);
        if (testType is null)
            return Result<ScheduleTestAppointmentResponse>
                .NotFound("TestType", request.TestTypeId);

        // ── 4. Already passed this test? ───────────────────────────────────
        bool alreadyPassed = await testAppointmentRepository.HasPassedTestAsync(
            request.LocalDrivingLicenseApplicationId, request.TestTypeId, cancellationToken);

        if (alreadyPassed)
            return Result<ScheduleTestAppointmentResponse>
                .BusinessRuleViolation("ALREADY_PASSED",
                    $"The applicant has already passed the {testType.TestTypeTitle} test.");

        // ── 5. No active (unlocked) appointment? ──────────────────────────
        bool hasActive = await testAppointmentRepository.HasActiveAppointmentAsync(
            request.LocalDrivingLicenseApplicationId, request.TestTypeId, cancellationToken);

        if (hasActive)
            return Result<ScheduleTestAppointmentResponse>
                .BusinessRuleViolation("ACTIVE_APPOINTMENT_EXISTS",
                    $"There is already an active appointment for the {testType.TestTypeTitle} test.");

        // ── 6. Prerequisite tests must be passed ───────────────────────────
        if (request.TestTypeId == TestTypeConstants.Written)
        {
            bool visionPassed = await testAppointmentRepository.HasPassedTestAsync(
                request.LocalDrivingLicenseApplicationId, TestTypeConstants.Vision, cancellationToken);
            if (!visionPassed)
                return Result<ScheduleTestAppointmentResponse>
                    .BusinessRuleViolation("PREREQUISITE_NOT_MET",
                        "The Vision test must be passed before scheduling the Written test.");
        }
        else if (request.TestTypeId == TestTypeConstants.Practical)
        {
            bool visionPassed = await testAppointmentRepository.HasPassedTestAsync(
                request.LocalDrivingLicenseApplicationId, TestTypeConstants.Vision, cancellationToken);
            bool writtenPassed = await testAppointmentRepository.HasPassedTestAsync(
                request.LocalDrivingLicenseApplicationId, TestTypeConstants.Written, cancellationToken);
            if (!visionPassed || !writtenPassed)
                return Result<ScheduleTestAppointmentResponse>
                    .BusinessRuleViolation("PREREQUISITE_NOT_MET",
                        "Both the Vision and Written tests must be passed before scheduling the Practical test.");
        }

        // ── 7. Determine if retake (previous failed attempt exists) ───────
        int? retakeAppId = null;
        decimal? retakeAppFees = null;

        // Check if there's a previous failed attempt (locked appointment with failed test)
        var previousAppointments = await testAppointmentRepository
            .GetByLocalApplicationIdAndTypeAsync(
                request.LocalDrivingLicenseApplicationId, request.TestTypeId, cancellationToken);

        bool hasPreviousFailedAttempt = previousAppointments
            .Any(ta => ta.IsLocked && ta.Test is { TestResult: false });

        // ── 8. Create retake application + appointment inside a transaction ─
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        if (hasPreviousFailedAttempt)
        {
            // Auto-create a Retake Test Application
            var retakeAppType = await applicationTypeRepository.GetByIdAsync(
                ApplicationTypeConstants.RetakeTest, cancellationToken);

            if (retakeAppType is null)
                return Result<ScheduleTestAppointmentResponse>
                    .NotFound("ApplicationType", ApplicationTypeConstants.RetakeTest);

            var retakeApp = new ApplicationEntity
            {
                ApplicantPersonId = ldla.Application.ApplicantPersonId,
                ApplicationTypeId = ApplicationTypeConstants.RetakeTest,
                CreatedByUserId = userId,
                ApplicationDate = DateTime.UtcNow,
                LastStatusDate = DateTime.UtcNow,
                ApplicationStatus = ApplicationStatus.Completed,
                PaidFees = retakeAppType.ApplicationFees,
            };

            await applicationRepository.AddAsync(retakeApp, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            retakeAppId = retakeApp.ApplicationId;
            retakeAppFees = retakeAppType.ApplicationFees;
        }

        var appointment = new TestAppointment
        {
            TestTypeId = request.TestTypeId,
            LocalDrivingLicenseApplicationId = request.LocalDrivingLicenseApplicationId,
            CreatedByUserId = userId,
            RetakeTestApplicationId = retakeAppId,
            AppointmentDate = request.AppointmentDate,
            PaidFees = testType.TestTypeFees,
            IsLocked = false,
        };

        await testAppointmentRepository.AddAsync(appointment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return Result<ScheduleTestAppointmentResponse>.Success(
            new ScheduleTestAppointmentResponse(
                appointment.TestAppointmentId,
                appointment.TestTypeId,
                appointment.LocalDrivingLicenseApplicationId,
                appointment.AppointmentDate,
                appointment.PaidFees,
                retakeAppId,
                retakeAppFees),
            "Test appointment scheduled successfully.");
    }
}

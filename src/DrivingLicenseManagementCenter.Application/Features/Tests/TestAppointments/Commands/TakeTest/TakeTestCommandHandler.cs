using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Commands.TakeTest;

public class TakeTestCommandHandler(
    ITestAppointmentRepository testAppointmentRepository,
    ITestRepository testRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<TakeTestCommand, Result<TakeTestResponse>>
{
    public async Task<Result<TakeTestResponse>> Handle(
        TakeTestCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Load appointment with details ───────────────────────────────
        var appointment = await testAppointmentRepository
            .GetByIdWithDetailsAsync(request.TestAppointmentId, cancellationToken);

        if (appointment is null)
            return Result<TakeTestResponse>
                .NotFound("TestAppointment", request.TestAppointmentId);

        // ── 2. Appointment must not be locked ──────────────────────────────
        if (appointment.IsLocked)
            return Result<TakeTestResponse>
                .BusinessRuleViolation("APPOINTMENT_LOCKED",
                    "This appointment is already locked. A test result has already been recorded.");

        // ── 3. Must not already have a test result ─────────────────────────
        if (appointment.Test is not null)
            return Result<TakeTestResponse>
                .BusinessRuleViolation("TEST_ALREADY_TAKEN",
                    "A test result has already been recorded for this appointment.");

        // ── 4. Create the test result ──────────────────────────────────────
        var test = new Test
        {
            TestAppointmentId = request.TestAppointmentId,
            CreatedByUserId = userId,
            TestResult = request.TestResult,
            Notes = request.Notes,
        };

        await testRepository.AddAsync(test, cancellationToken);

        // ── 5. Lock the appointment ────────────────────────────────────────
        appointment.IsLocked = true;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TakeTestResponse>.Success(
            new TakeTestResponse(
                test.TestId,
                test.TestAppointmentId,
                test.TestResult,
                test.Notes),
            request.TestResult
                ? "Test passed! Congratulations."
                : "Test failed. The applicant may schedule a retake.");
    }
}

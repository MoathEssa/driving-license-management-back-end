using DrivingLicenseManagementCenter.Application.Common.ApiResponse;
using DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Commands.ScheduleTestAppointment;
using DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Commands.TakeTest;
using DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Queries.GetTestAppointmentsByType;
using DrivingLicenseManagementCenter.Application.Features.Tests.TestTypes.Commands.UpdateTestType;
using DrivingLicenseManagementCenter.Application.Features.Tests.TestTypes.Queries.GetAllTestTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class TestsController(IMediator mediator) : AppController(mediator)
{
    // ── Test Types ────────────────────────────────────────────────────────

    [HttpGet("types")]
    public async Task<IActionResult> GetAllTypes(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllTestTypesQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("types/{id:int}")]
    public async Task<IActionResult> UpdateType(
        int id,
        [FromBody] UpdateTestTypeCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.TestTypeId)
            return BadRequest(ApiResponseHandler.BadRequest<string>(
                "Route id does not match body TestTypeId."));

        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    // ── Test Appointments ──────────────────────────────────────────────────

    /// <summary>
    /// GET /api/Tests/{ldlaId}/appointments/{testTypeId}
    /// Returns all appointments for a given LDLA + test type.
    /// </summary>
    [HttpGet("{ldlaId:int}/appointments/{testTypeId:int}")]
    public async Task<IActionResult> GetAppointments(
        int ldlaId, int testTypeId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetTestAppointmentsByTypeQuery(ldlaId, testTypeId), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// POST /api/Tests/{ldlaId}/appointments
    /// Schedules a new test appointment. Auto-creates a Retake Application when needed.
    /// </summary>
    [HttpPost("{ldlaId:int}/appointments")]
    public async Task<IActionResult> Schedule(
        int ldlaId,
        [FromBody] ScheduleTestAppointmentRequest body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new ScheduleTestAppointmentCommand(ldlaId, body.TestTypeId, body.AppointmentDate),
            cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// PUT /api/Tests/appointments/{appointmentId}/result
    /// Records the pass/fail result and locks the appointment.
    /// </summary>
    [HttpPut("appointments/{appointmentId:int}/result")]
    public async Task<IActionResult> RecordResult(
        int appointmentId,
        [FromBody] TakeTestRequest body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new TakeTestCommand(appointmentId, body.TestResult, body.Notes),
            cancellationToken);
        return HandleResult(result);
    }

}

// ── Request body records ───────────────────────────────────────────────────

public record ScheduleTestAppointmentRequest(int TestTypeId, DateTime AppointmentDate);
public record TakeTestRequest(bool TestResult, string? Notes);

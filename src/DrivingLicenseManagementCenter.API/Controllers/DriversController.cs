using DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.IssueLicenseFirstTime;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.ReplaceLicense;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.RenewLicense;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetAllDrivers;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetDriverLicenses;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseByApplicationId;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseById;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseForRenewal;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseForReplacement;
using DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicensesByPersonId;
using DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Commands.DetainLicense;
using DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Queries.GetLicenseForDetain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class DriversController(IMediator mediator) : AppController(mediator)
{
    // GET /api/Drivers
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllDriversQuery(), cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/{id}/licenses
    [HttpGet("{id:int}/licenses")]
    public async Task<IActionResult> GetLicenses(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetDriverLicensesQuery(id), cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/licenses/{licenseId}
    [HttpGet("licenses/{licenseId:int}")]
    public async Task<IActionResult> GetLicenseById(int licenseId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLicenseByIdQuery(licenseId), cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/licenses/by-application/{applicationId}
    [HttpGet("licenses/by-application/{applicationId:int}")]
    public async Task<IActionResult> GetLicenseByApplication(int applicationId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLicenseByApplicationIdQuery(applicationId), cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/licenses/by-person/{personId}
    [HttpGet("licenses/by-person/{personId:int}")]
    public async Task<IActionResult> GetLicensesByPerson(int personId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLicensesByPersonIdQuery(personId), cancellationToken);
        return HandleResult(result);
    }

    // POST /api/Drivers/{ldlaId}/issue-license
    [HttpPost("{ldlaId:int}/issue-license")]
    public async Task<IActionResult> IssueLicense(
        int ldlaId,
        [FromBody] IssueLicenseRequest? body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new IssueLicenseFirstTimeCommand(ldlaId, body?.Notes),
            cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/licenses/{licenseId}/renewal-preview
    [HttpGet("licenses/{licenseId:int}/renewal-preview")]
    public async Task<IActionResult> GetRenewalPreview(int licenseId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLicenseForRenewalQuery(licenseId), cancellationToken);
        return HandleResult(result);
    }

    // POST /api/Drivers/licenses/{licenseId}/renew
    [HttpPost("licenses/{licenseId:int}/renew")]
    public async Task<IActionResult> RenewLicense(
        int licenseId,
        [FromBody] RenewLicenseRequest? body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new RenewLicenseCommand(licenseId, body?.Notes),
            cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/licenses/{licenseId}/replacement-preview
    [HttpGet("licenses/{licenseId:int}/replacement-preview")]
    public async Task<IActionResult> GetReplacementPreview(int licenseId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLicenseForReplacementQuery(licenseId), cancellationToken);
        return HandleResult(result);
    }

    // POST /api/Drivers/licenses/{licenseId}/replace
    [HttpPost("licenses/{licenseId:int}/replace")]
    public async Task<IActionResult> ReplaceLicense(
        int licenseId,
        [FromBody] ReplaceLicenseRequest body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new ReplaceLicenseCommand(licenseId, body.ReasonType, body.Notes),
            cancellationToken);
        return HandleResult(result);
    }

    // GET /api/Drivers/licenses/{licenseId}/detain-preview
    [HttpGet("licenses/{licenseId:int}/detain-preview")]
    public async Task<IActionResult> GetDetainPreview(int licenseId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetLicenseForDetainQuery(licenseId), cancellationToken);
        return HandleResult(result);
    }

    // POST /api/Drivers/licenses/{licenseId}/detain
    [HttpPost("licenses/{licenseId:int}/detain")]
    public async Task<IActionResult> DetainLicense(
        int licenseId,
        [FromBody] DetainLicenseRequest body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new DetainLicenseCommand(licenseId, body.FineFees, body.Notes),
            cancellationToken);
        return HandleResult(result);
    }
}

public record IssueLicenseRequest(string? Notes);
public record RenewLicenseRequest(string? Notes);
public record ReplaceLicenseRequest(int ReasonType, string? Notes);
public record DetainLicenseRequest(decimal FineFees, string? Notes);

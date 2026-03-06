using DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Commands.ReleaseLicense;
using DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Queries.GetAllDetainedLicenses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class DetainedLicensesController(IMediator mediator) : AppController(mediator)
{
    // GET /api/DetainedLicenses
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllDetainedLicensesQuery(), cancellationToken);
        return HandleResult(result);
    }

    // POST /api/DetainedLicenses/{detainId}/release
    [HttpPost("{detainId:int}/release")]
    public async Task<IActionResult> Release(
        int detainId,
        [FromBody] ReleaseDetainedRequest? body,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new ReleaseLicenseCommand(detainId, body?.Notes),
            cancellationToken);
        return HandleResult(result);
    }
}

public record ReleaseDetainedRequest(string? Notes);

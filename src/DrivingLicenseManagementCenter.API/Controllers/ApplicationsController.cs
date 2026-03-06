using DrivingLicenseManagementCenter.Application.Common.ApiResponse;
using DrivingLicenseManagementCenter.Application.Features.Applications.ApplicationTypes.Commands.UpdateApplicationType;
using DrivingLicenseManagementCenter.Application.Features.Applications.ApplicationTypes.Queries.GetAllApplicationTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class ApplicationsController(IMediator mediator) : AppController(mediator)
{
    // ── Application Types ──────────────────────────────────────────────────

    [HttpGet("types")]
    public async Task<IActionResult> GetAllTypes(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllApplicationTypesQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("types/{id:int}")]
    public async Task<IActionResult> UpdateType(
        int id,
        [FromBody] UpdateApplicationTypeCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.ApplicationTypeId)
            return BadRequest(ApiResponseHandler.BadRequest<string>(
                "Route id does not match body ApplicationTypeId."));

        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}

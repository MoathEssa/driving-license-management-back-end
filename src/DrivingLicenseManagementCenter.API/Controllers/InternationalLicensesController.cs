using DrivingLicenseManagementCenter.Application.Features.International.Commands.IssueInternationalLicense;
using DrivingLicenseManagementCenter.Application.Features.International.Queries.GetAllInternationalLicenses;
using DrivingLicenseManagementCenter.Application.Features.International.Queries.GetInternationalLicensesByDriverId;
using DrivingLicenseManagementCenter.Application.Features.International.Queries.GetLicenseForInternational;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class InternationalLicensesController(IMediator mediator) : AppController(mediator)
{
    /// <summary>
    /// Returns all issued international licenses with full details from the view.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllInternationalLicensesQuery(), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Validates a local license for international issuance and returns its details.
    /// </summary>
    [HttpGet("license/{localLicenseId:int}/validate")]
    public async Task<IActionResult> ValidateLicenseForInternational(
        int localLicenseId,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetLicenseForInternationalQuery(localLicenseId),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Issues a new international driving license for the given local license.
    /// </summary>
    [HttpPost("license/{localLicenseId:int}/issue")]
    public async Task<IActionResult> IssueInternationalLicense(
        int localLicenseId,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new IssueInternationalLicenseCommand(localLicenseId),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Returns all international licenses for a specific driver.
    /// </summary>
    [HttpGet("driver/{driverId:int}")]
    public async Task<IActionResult> GetByDriver(int driverId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetInternationalLicensesByDriverIdQuery(driverId),
            cancellationToken);
        return HandleResult(result);
    }
}

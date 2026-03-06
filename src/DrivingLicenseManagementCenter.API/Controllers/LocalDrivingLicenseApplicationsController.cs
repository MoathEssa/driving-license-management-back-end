using DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Commands.CancelLocalDrivingLicenseApplication;
using DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Commands.CreateLocalDrivingLicenseApplication;
using DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Queries.GetAllLocalDrivingLicenseApplications;
using DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Queries.GetLocalDrivingLicenseApplicationDetails;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class LocalDrivingLicenseApplicationsController(IMediator mediator) : AppController(mediator)
{
    /// <summary>
    /// GET /api/LocalDrivingLicenseApplications
    /// Returns the list view with passed-tests count for all local DL applications.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetAllLocalDrivingLicenseApplicationsQuery(), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// POST /api/LocalDrivingLicenseApplications
    /// Creates a new local driving license application for the given person and license class.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateLocalDrivingLicenseApplicationCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// PUT /api/LocalDrivingLicenseApplications/{id}/cancel
    /// Cancels a local driving license application. Only New applications can be cancelled.
    /// </summary>
    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new CancelLocalDrivingLicenseApplicationCommand(id), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// GET /api/LocalDrivingLicenseApplications/{applicationId}/details
    /// Returns LDLA summary details (passed tests count, class, name, status).
    /// </summary>
    [HttpGet("{applicationId:int}/details")]
    public async Task<IActionResult> GetDetails(int applicationId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetLocalDrivingLicenseApplicationDetailsQuery(applicationId), cancellationToken);
        return HandleResult(result);
    }
}

using DrivingLicenseManagementCenter.Application.Features.Dashboard.Queries.GetDashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class DashboardController(IMediator mediator) : AppController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetDashboardQuery(), cancellationToken);
        return HandleResult(result);
    }
}

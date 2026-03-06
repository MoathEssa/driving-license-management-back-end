using DrivingLicenseManagementCenter.Application.Features.Applications.LicenseClasses.Queries.GetAllLicenseClasses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class LicenseClassesController(IMediator mediator) : AppController(mediator)
{
    /// <summary>
    /// GET /api/LicenseClasses
    /// Returns all driving license classes with fees.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllLicenseClassesQuery(), cancellationToken);
        return HandleResult(result);
    }
}

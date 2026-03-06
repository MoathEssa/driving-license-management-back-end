using DrivingLicenseManagementCenter.Application.Common.ApiResponse;
using DrivingLicenseManagementCenter.Application.Features.People.Commands.CreatePerson;
using DrivingLicenseManagementCenter.Application.Features.People.Commands.DeletePerson;
using DrivingLicenseManagementCenter.Application.Features.People.Commands.UpdatePerson;
using DrivingLicenseManagementCenter.Application.Features.People.Commands.UpdatePersonImage;
using DrivingLicenseManagementCenter.Application.Features.People.Queries.GetAllPersons;
using DrivingLicenseManagementCenter.Application.Features.People.Queries.GetPersonById;
using DrivingLicenseManagementCenter.Application.Features.People.Queries.GetPersonByNationalNo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

[Authorize]
public class PeopleController(IMediator mediator) : AppController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllPersonsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetPersonByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("by-national-no/{nationalNo}")]
    public async Task<IActionResult> GetByNationalNo(string nationalNo, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetPersonByNationalNoQuery(nationalNo), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePersonCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return HandleResult(result);

        return Ok(ApiResponseHandler.Created(result.Value!, "Person created successfully."));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePersonCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.PersonId)
            return BadRequest(ApiResponseHandler.BadRequest<string>("Route id does not match body PersonId."));

        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new DeletePersonCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch("{id:int}/image")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage(
        int id,
        IFormFile image,
        CancellationToken cancellationToken)
    {
        if (image is null || image.Length == 0)
            return BadRequest(ApiResponseHandler.BadRequest<string>("No image provided."));

        var allowed = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
        if (!allowed.Contains(image.ContentType.ToLowerInvariant()))
            return BadRequest(ApiResponseHandler.BadRequest<string>("Invalid image type. Allowed: jpeg, png, gif, webp."));

        await using var stream = image.OpenReadStream();
        var result = await Mediator.Send(
            new UpdatePersonImageCommand(id, stream, image.ContentType, image.FileName),
            cancellationToken);

        return HandleResult(result);
    }
}

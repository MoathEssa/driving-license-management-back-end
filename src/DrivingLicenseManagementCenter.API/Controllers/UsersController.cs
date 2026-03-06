using System.Security.Claims;
using DrivingLicenseManagementCenter.Application.Common.ApiResponse;
using DrivingLicenseManagementCenter.Application.Features.Users.Commands.CreateUser;
using DrivingLicenseManagementCenter.Application.Features.Users.Commands.ResendInvitation;
using DrivingLicenseManagementCenter.Application.Features.Users.Commands.SendEmail;
using DrivingLicenseManagementCenter.Application.Features.Users.Commands.SetUserActive;
using DrivingLicenseManagementCenter.Application.Features.Users.Queries.GetAllUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

// ─── Request body records ────────────────────────────────────────────────────

public record SendEmailRequest(string Subject, string Message);
public record SetUserActiveRequest(bool IsActive);

// ─── Controller ───────────────────────────────────────────────────────────────

[Authorize(Roles = "Admin")]
public class UsersController(IMediator mediator) : AppController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllUsersQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return HandleResult(result);

        return Ok(ApiResponseHandler.Created(result.Value!, message: "User created. Invitation email sent."));
    }

    [HttpPost("{userId:int}/resend-invitation")]
    public async Task<IActionResult> ResendInvitation(
        int userId,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new ResendInvitationCommand(userId), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Sends a custom email to the specified user.</summary>
    [HttpPost("{userId:int}/send-email")]
    public async Task<IActionResult> SendEmail(
        int userId,
        [FromBody] SendEmailRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SendEmailCommand(userId, request.Subject, request.Message);
        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>Activates or deactivates a user account (admin cannot deactivate themselves).</summary>
    [HttpPut("{userId:int}/set-active")]
    public async Task<IActionResult> SetUserActive(
        int userId,
        [FromBody] SetUserActiveRequest request,
        CancellationToken cancellationToken)
    {
        var requestingUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var command = new SetUserActiveCommand(userId, request.IsActive, requestingUserId);
        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}

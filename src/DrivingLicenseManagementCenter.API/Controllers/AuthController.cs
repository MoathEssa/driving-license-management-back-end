using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;
using DrivingLicenseManagementCenter.Application.Common.ApiResponse;
using DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Login;
using DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Logout;
using DrivingLicenseManagementCenter.Application.Features.Auth.Commands.RefreshToken;
using DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Register;
using DrivingLicenseManagementCenter.Application.Features.Auth.Queries.GetCurrentUser;
using DrivingLicenseManagementCenter.Application.Features.Users.Commands.ForgotPassword;
using DrivingLicenseManagementCenter.Application.Features.Users.Commands.SetPassword;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DrivingLicenseManagementCenter.API.Controllers;

public class AuthController(IMediator mediator) : AppController(mediator)
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return HandleResult(result);

        var authResult = result.Value!;

        // Set refresh token in HttpOnly cookie
        SetRefreshTokenCookie(authResult.RefreshToken, authResult.RefreshTokenExpiration);

        var loginResponse = new LoginResponse(authResult.User, authResult.AccessToken);
        return Ok(ApiResponseHandler.Created(loginResponse, message: "Registration successful."));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return HandleResult(result);

        var authResult = result.Value!;

        // Set refresh token in HttpOnly cookie
        SetRefreshTokenCookie(authResult.RefreshToken, authResult.RefreshTokenExpiration);

        var loginResponse = new LoginResponse(authResult.User, authResult.AccessToken);
        return Ok(ApiResponseHandler.Success(loginResponse, message: "Login successful."));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
            return BadRequest(ApiResponseHandler.BadRequest<string>("No refresh token found."));

        var result = await Mediator.Send(new LogoutCommand(refreshToken), cancellationToken);

        // Remove the cookie
        Response.Cookies.Delete("refreshToken");

        return HandleResult(result);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
        CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(ApiResponseHandler.Unauthorized<LoginResponse>("No refresh token found."));

        var result = await Mediator.Send(
            new RefreshTokenCommand(refreshToken), cancellationToken);

        if (!result.IsSuccess)
            return HandleResult(result);

        var authResult = result.Value!;

        // Set new refresh token in HttpOnly cookie
        SetRefreshTokenCookie(authResult.RefreshToken, authResult.RefreshTokenExpiration);

        var loginResponse = new LoginResponse(authResult.User, authResult.AccessToken);
        return Ok(ApiResponseHandler.Success(loginResponse, message: "Token refreshed successfully."));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetCurrentUserQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("set-password")]
    [AllowAnonymous]
    public async Task<IActionResult> SetPassword(
        [FromBody] SetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    private void SetRefreshTokenCookie(string token, DateTime expires)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expires
        };

        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}

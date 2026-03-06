using System.Web;
using DrivingLicenseManagementCenter.Application.Abstractions.Services;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler(
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IConfiguration configuration)
    : IRequestHandler<ForgotPasswordCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        // SECURITY: Always return the same message to prevent user enumeration
        const string safeMessage = "If an account with that email exists, a password reset link has been sent.";

        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Result<string>.Success(safeMessage);

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var frontendUrl = configuration["AppSettings:FrontendBaseUrl"] ?? "http://localhost:5173";
        var encodedToken = HttpUtility.UrlEncode(token);
        var resetLink = $"{frontendUrl}/auth/reset-password?userId={user.Id}&token={encodedToken}";

        var emailBody = $"""
            <h2>Password Reset — DVLD Management Center</h2>
            <p>You requested a password reset. Click the link below:</p>
            <p><a href="{resetLink}">Reset Your Password</a></p>
            <p>This link will expire in 24 hours.</p>
            <p>If you did not request this, please ignore this email.</p>
            """;

        await emailService.SendEmailAsync(
            request.Email,
            "Reset Your Password — DVLD Management Center",
            emailBody,
            cancellationToken);

        return Result<string>.Success(safeMessage);
    }
}

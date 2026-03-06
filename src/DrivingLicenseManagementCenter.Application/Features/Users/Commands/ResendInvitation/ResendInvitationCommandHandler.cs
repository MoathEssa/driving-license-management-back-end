using System.Web;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Services;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.ResendInvitation;

public class ResendInvitationCommandHandler(
    IApplicationUserRepository userRepository,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IConfiguration configuration)
    : IRequestHandler<ResendInvitationCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        ResendInvitationCommand request, CancellationToken cancellationToken)
    {
        // 1. Find user with person navigation
        var user = await userRepository.GetByIdWithPersonAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<string>.NotFound("User", request.UserId);

        // 2. Only resend if the user hasn't set their password yet
        if (user.EmailConfirmed)
            return Result<string>.Conflict(
                "This user has already confirmed their email and set their password.");

        // 3. Generate a new set-password token
        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        // 4. Build link and send email
        var frontendUrl = configuration["AppSettings:FrontendBaseUrl"] ?? "http://localhost:5173";
        var encodedToken = HttpUtility.UrlEncode(token);
        var setPasswordLink = $"{frontendUrl}/auth/set-password?userId={user.Id}&token={encodedToken}";

        var personName = user.Person is not null
            ? $"{user.Person.FirstName} {user.Person.LastName}"
            : user.Email ?? "User";

        var emailBody = $"""
            <h2>Password Setup Reminder — DVLD Management Center</h2>
            <p>Hello {personName},</p>
            <p>You have a pending account that still needs a password. Please click the link below to set your password:</p>
            <p><a href="{setPasswordLink}">Set Your Password</a></p>
            <p>This link will expire in 24 hours.</p>
            <p>If you did not expect this email, please ignore it.</p>
            """;

        await emailService.SendEmailAsync(
            user.Email!,
            "Reminder: Set Your Password — DVLD Management Center",
            emailBody,
            cancellationToken);

        return Result<string>.Success("Invitation email resent successfully.");
    }
}

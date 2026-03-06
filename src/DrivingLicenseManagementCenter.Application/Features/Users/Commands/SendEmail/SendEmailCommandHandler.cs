using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Services;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.SendEmail;

public class SendEmailCommandHandler(
    IApplicationUserRepository userRepository,
    IEmailService emailService)
    : IRequestHandler<SendEmailCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SendEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdWithPersonAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<string>.NotFound("User", request.UserId);

        if (string.IsNullOrWhiteSpace(user.Email))
            return Result<string>.ValidationError("User does not have a valid email address.");

        var personName = user.Person is not null
            ? $"{user.Person.FirstName} {user.Person.LastName}"
            : user.Email;

        var encodedMessage = System.Web.HttpUtility.HtmlEncode(request.Message)
            .Replace("\n", "<br/>");

        var htmlBody = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
                <h2 style="color: #2563eb;">Message from DVLD Management Center</h2>
                <p>Dear {System.Web.HttpUtility.HtmlEncode(personName)},</p>
                <div style="background:#f9fafb; border-left:4px solid #2563eb; padding:16px; border-radius:4px; margin:16px 0;">
                    {encodedMessage}
                </div>
                <hr style="border: 1px solid #e5e7eb; margin-top: 24px;"/>
                <p style="color: #6b7280; font-size: 12px;">
                    This message was sent to you by a DVLD Management Center administrator.
                    Please do not reply to this email.
                </p>
            </div>
            """;

        await emailService.SendEmailAsync(user.Email, request.Subject, htmlBody, cancellationToken);

        return Result<string>.Success($"Email sent successfully to {user.Email}.");
    }
}

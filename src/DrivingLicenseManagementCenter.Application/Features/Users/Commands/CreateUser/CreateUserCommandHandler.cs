using System.Web;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Services;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler(
    IPersonRepository personRepository,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IEfUnitOfWork unitOfWork,
    IConfiguration configuration)
    : IRequestHandler<CreateUserCommand, Result<CreateUserResponse>>
{
    public async Task<Result<CreateUserResponse>> Handle(
        CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate person exists and load user navigation
        var person = await personRepository.GetWithUserAsync(request.PersonId, cancellationToken);
        if (person is null)
            return Result<CreateUserResponse>.NotFound("Person", request.PersonId);

        // 2. Check person doesn't already have a user account
        if (person.User is not null)
            return Result<CreateUserResponse>.Conflict(
                $"Person '{person.FirstName} {person.LastName}' already has a user account.");

        // 3. Check email uniqueness
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result<CreateUserResponse>.Duplicate("Email", request.Email);

        // 4. Create user WITHOUT password
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            PersonId = person.PersonId,
            IsActive = true,
            EmailConfirmed = false
        };

        var createResult = await userManager.CreateAsync(user); // no password!
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            return Result<CreateUserResponse>.ValidationError(errors);
        }

        // 5. Assign role
        await userManager.AddToRoleAsync(user, request.Role ?? "User");

        // 6. Generate set-password token
        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        // 7. Build link and send email
        var frontendUrl = configuration["AppSettings:FrontendBaseUrl"] ?? "http://localhost:5173";
        var encodedToken = HttpUtility.UrlEncode(token);
        var setPasswordLink = $"{frontendUrl}/auth/set-password?userId={user.Id}&token={encodedToken}";

        var emailBody = $"""
            <h2>Welcome to DVLD Management Center</h2>
            <p>Hello {person.FirstName} {person.LastName},</p>
            <p>An account has been created for you. Please click the link below to set your password:</p>
            <p><a href="{setPasswordLink}">Set Your Password</a></p>
            <p>This link will expire in 24 hours.</p>
            <p>If you did not expect this email, please ignore it.</p>
            """;

        await emailService.SendEmailAsync(
            request.Email,
            "Set Your Password — DVLD Management Center",
            emailBody,
            cancellationToken);

        // 8. Update person email if different
        if (person.Email != request.Email)
        {
            person.Email = request.Email;
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var fullName = $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}"
            .Replace("  ", " ").Trim();

        return Result<CreateUserResponse>.Success(
            new CreateUserResponse(user.Id, request.Email, fullName,
                "User created. Set-password email sent."));
    }
}

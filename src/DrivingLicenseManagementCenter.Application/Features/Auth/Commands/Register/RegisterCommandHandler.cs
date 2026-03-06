using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.Errors;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(
    UserManager<ApplicationUser> userManager,
    IPersonRepository personRepository,
    ITokenService tokenService,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<RegisterCommand, Result<AuthResultInternal>>
{
    public async Task<Result<AuthResultInternal>> Handle(RegisterCommand request,
        CancellationToken cancellationToken)
    {
        // Check if email already exists
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result<AuthResultInternal>.Conflict("A user with this email already exists.");

        // Check if national number already exists
        if (await personRepository.ExistsByNationalNoAsync(request.NationalNo, cancellationToken))
            return Result<AuthResultInternal>.Duplicate("NationalNo", "A person with this national number already exists.");

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        // Create Person
        var person = new Person
        {
            NationalNo = request.NationalNo,
            FirstName = request.FirstName,
            SecondName = request.SecondName,
            ThirdName = request.ThirdName,
            LastName = request.LastName,
            DateOfBirth = DateOnly.FromDateTime(request.DateOfBirth),
            Gender = request.Gender
        };

        await personRepository.AddAsync(person, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Create ApplicationUser
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            PersonId = person.PersonId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var identityResult = await userManager.CreateAsync(user, request.Password);
        if (!identityResult.Succeeded)
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            var errors = identityResult.Errors.Select(e => e.Description).ToList();
            return Result<AuthResultInternal>.ValidationError(string.Join("; ", errors));
        }

        // Assign default role
        await userManager.AddToRoleAsync(user, "User");

        var roles = await userManager.GetRolesAsync(user);
        var fullName = $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}".Trim();

        // Generate tokens
        var accessToken = tokenService.GenerateAccessToken(user, roles);
        var refreshToken = tokenService.GenerateRefreshToken();
        var refreshTokenExpiration = DateTime.UtcNow.AddDays(tokenService.GetRefreshTokenExpirationDays());

        // Store refresh token
        var refreshTokenEntity = new Domain.Entities.Auth.RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = refreshTokenExpiration,
            CreatedAt = DateTime.UtcNow
        };

        user.RefreshTokens.Add(refreshTokenEntity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        var authResponse = new AuthResponse(user.Id, user.Email!, fullName, roles);
        var result = new AuthResultInternal(authResponse, accessToken, refreshToken, refreshTokenExpiration);

        return Result<AuthResultInternal>.Success(result);
    }
}

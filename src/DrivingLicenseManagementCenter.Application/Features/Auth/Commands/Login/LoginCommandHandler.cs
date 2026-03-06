using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.Errors;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IApplicationUserRepository userRepository,
    ITokenService tokenService,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<LoginCommand, Result<AuthResultInternal>>
{
    public async Task<Result<AuthResultInternal>> Handle(LoginCommand request,
        CancellationToken cancellationToken)
    {
        // Find user with person navigation
        var user = await userRepository.GetByEmailWithPersonAsync(request.Email, cancellationToken);
        if (user is null)
            return Result<AuthResultInternal>.Unauthorized("Invalid email or password.");

        if (!user.IsActive)
            return Result<AuthResultInternal>.Forbidden("Your account has been deactivated. Contact support.");

        // Verify password
        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            return Result<AuthResultInternal>.Unauthorized("Invalid email or password.");

        var roles = await userManager.GetRolesAsync(user);
        var person = user.Person;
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

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var authResponse = new AuthResponse(user.Id, user.Email!, fullName, roles);
        var result = new AuthResultInternal(authResponse, accessToken, refreshToken, refreshTokenExpiration);

        return Result<AuthResultInternal>.Success(result);
    }
}

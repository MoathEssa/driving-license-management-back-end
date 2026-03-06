using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.Errors;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;
using Microsoft.AspNetCore.Identity;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IApplicationUserRepository userRepository,
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<RefreshTokenCommand, Result<AuthResultInternal>>
{
    public async Task<Result<AuthResultInternal>> Handle(RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        // Find the valid refresh token with its user
        var existingToken = await refreshTokenRepository.GetValidTokenWithUserAsync(
            request.RefreshToken, cancellationToken);

        if (existingToken is null)
            return Result<AuthResultInternal>.Unauthorized("Invalid or expired refresh token.");

        var user = existingToken.User;

        if (!user.IsActive)
            return Result<AuthResultInternal>.Forbidden("Your account has been deactivated.");

        // Load person navigation if not loaded
        var userWithPerson = await userRepository.GetByIdWithPersonAsync(user.Id, cancellationToken);
        if (userWithPerson is null)
            return Result<AuthResultInternal>.NotFound("User", user.Id);

        // Revoke old token
        refreshTokenRepository.RevokeToken(existingToken, "Replaced by new token");

        var roles = await userManager.GetRolesAsync(user);
        var person = userWithPerson.Person;
        var fullName = $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}".Trim();

        // Generate new tokens
        var newAccessToken = tokenService.GenerateAccessToken(user, roles);
        var newRefreshToken = tokenService.GenerateRefreshToken();
        var newRefreshTokenExpiration = DateTime.UtcNow.AddDays(tokenService.GetRefreshTokenExpirationDays());

        // Store new refresh token
        var refreshTokenEntity = new Domain.Entities.Auth.RefreshToken
        {
            Token = newRefreshToken,
            UserId = user.Id,
            ExpiresAt = newRefreshTokenExpiration,
            CreatedAt = DateTime.UtcNow
        };

        await refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var authResponse = new AuthResponse(user.Id, user.Email!, fullName, roles);
        var result = new AuthResultInternal(authResponse, newAccessToken, newRefreshToken, newRefreshTokenExpiration);

        return Result<AuthResultInternal>.Success(result);
    }
}

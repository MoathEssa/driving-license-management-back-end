using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.Errors;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await refreshTokenRepository.GetValidTokenAsync(
            request.RefreshToken, cancellationToken);

        if (refreshToken is null)
            return Result.NotFound("RefreshToken", "Invalid or expired refresh token.");

        refreshTokenRepository.RevokeToken(refreshToken, "Logged out by user");
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

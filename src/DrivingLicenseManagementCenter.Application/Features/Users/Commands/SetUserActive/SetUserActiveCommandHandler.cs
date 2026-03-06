using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.SetUserActive;

public class SetUserActiveCommandHandler(
    IApplicationUserRepository userRepository,
    UserManager<ApplicationUser> userManager)
    : IRequestHandler<SetUserActiveCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SetUserActiveCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdWithPersonAsync(request.TargetUserId, cancellationToken);
        if (user is null)
            return Result<string>.NotFound("User", request.TargetUserId);

        // Admins cannot deactivate their own account
        if (!request.IsActive && request.TargetUserId == request.RequestingUserId)
            return Result<string>.Forbidden("You cannot deactivate your own account.");

        if (user.IsActive == request.IsActive)
        {
            var currentState = request.IsActive ? "active" : "inactive";
            return Result<string>.Conflict($"User is already {currentState}.");
        }

        user.IsActive = request.IsActive;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var errors = string.Join("; ", updateResult.Errors.Select(e => e.Description));
            return Result<string>.ValidationError(errors);
        }

        var action = request.IsActive ? "activated" : "deactivated";
        return Result<string>.Success($"User has been {action} successfully.");
    }
}

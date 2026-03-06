using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.SetUserActive;

/// <param name="TargetUserId">The user whose active state is being changed.</param>
/// <param name="IsActive">The desired active state.</param>
/// <param name="RequestingUserId">The admin performing the action (used to prevent self-deactivation).</param>
public record SetUserActiveCommand(int TargetUserId, bool IsActive, int RequestingUserId)
    : IRequest<Result<string>>;

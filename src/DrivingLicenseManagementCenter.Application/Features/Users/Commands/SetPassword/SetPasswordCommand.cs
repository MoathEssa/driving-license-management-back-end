using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.SetPassword;

public record SetPasswordCommand(
    int UserId,
    string Token,
    string Password,
    string ConfirmPassword
) : IRequest<Result<string>>;

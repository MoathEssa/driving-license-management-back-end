using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    int PersonId,
    string Email,
    string? Role = "User"
) : IRequest<Result<CreateUserResponse>>;

public record CreateUserResponse(
    int UserId,
    string Email,
    string FullName,
    string Message);

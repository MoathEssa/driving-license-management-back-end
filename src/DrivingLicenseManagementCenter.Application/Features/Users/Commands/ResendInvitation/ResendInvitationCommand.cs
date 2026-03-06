using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.ResendInvitation;

public record ResendInvitationCommand(int UserId) : IRequest<Result<string>>;

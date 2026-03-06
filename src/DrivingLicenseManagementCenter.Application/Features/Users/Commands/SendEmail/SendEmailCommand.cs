using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Commands.SendEmail;

public record SendEmailCommand(int UserId, string Subject, string Message) : IRequest<Result<string>>;

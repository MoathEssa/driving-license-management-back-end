using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Commands.DeletePerson;

public record DeletePersonCommand(int PersonId) : IRequest<Result>;

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Queries.GetPersonById;

public record GetPersonByIdQuery(int PersonId) : IRequest<Result<PersonDto>>;

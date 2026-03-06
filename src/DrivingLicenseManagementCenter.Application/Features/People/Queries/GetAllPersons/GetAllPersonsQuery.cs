using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Queries.GetAllPersons;

public record GetAllPersonsQuery : IRequest<Result<IEnumerable<PersonDto>>>;

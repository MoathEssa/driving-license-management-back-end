using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Queries.GetPersonByNationalNo;

public record GetPersonByNationalNoQuery(string NationalNo) : IRequest<Result<PersonWithUserStatusDto>>;

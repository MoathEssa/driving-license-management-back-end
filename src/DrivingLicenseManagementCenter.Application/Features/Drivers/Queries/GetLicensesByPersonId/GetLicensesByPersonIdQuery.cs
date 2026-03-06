using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicensesByPersonId;

public record GetLicensesByPersonIdQuery(int PersonId)
    : IRequest<Result<IEnumerable<DriverLicenseDto>>>;

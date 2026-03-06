using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetDriverLicenses;

public record GetDriverLicensesQuery(int DriverId) : IRequest<Result<IEnumerable<DriverLicenseDto>>>;

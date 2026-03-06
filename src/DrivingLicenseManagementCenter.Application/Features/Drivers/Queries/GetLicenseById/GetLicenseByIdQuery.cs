using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseById;

public record GetLicenseByIdQuery(int LicenseId) : IRequest<Result<LicenseDetailsDto>>;

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseByApplicationId;

public record GetLicenseByApplicationIdQuery(int ApplicationId) : IRequest<Result<LicenseDetailsDto>>;

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseForRenewal;

public record GetLicenseForRenewalQuery(int LicenseId)
    : IRequest<Result<RenewLicensePreviewDto>>;

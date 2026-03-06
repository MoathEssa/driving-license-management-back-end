using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Queries.GetLicenseForDetain;

public record GetLicenseForDetainQuery(int LicenseId)
    : IRequest<Result<DetainLicensePreviewDto>>;

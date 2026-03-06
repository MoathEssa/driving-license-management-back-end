using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseForReplacement;

public record GetLicenseForReplacementQuery(int LicenseId)
    : IRequest<Result<ReplaceLicensePreviewDto>>;

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.International.Queries.GetLicenseForInternational;

/// <summary>
/// Validates a local license for international license issuance and returns its details.
/// </summary>
public record GetLicenseForInternationalQuery(int LocalLicenseId)
    : IRequest<Result<LicenseDetailsDto>>;

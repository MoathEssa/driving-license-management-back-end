using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.ReplaceLicense;

/// <param name="ReasonType">1 = Damaged, 2 = Lost</param>
public record ReplaceLicenseCommand(int LicenseId, int ReasonType, string? Notes)
    : IRequest<Result<ReplaceLicenseResponse>>;

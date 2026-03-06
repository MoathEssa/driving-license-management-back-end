using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.RenewLicense;

public record RenewLicenseCommand(int LicenseId, string? Notes)
    : IRequest<Result<RenewLicenseResponse>>;

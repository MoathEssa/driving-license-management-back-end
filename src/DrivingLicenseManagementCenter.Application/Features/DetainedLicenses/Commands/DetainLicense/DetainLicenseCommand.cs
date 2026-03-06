using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Commands.DetainLicense;

public record DetainLicenseCommand(int LicenseId, decimal FineFees, string? Notes)
    : IRequest<Result<DetainLicenseResponse>>;

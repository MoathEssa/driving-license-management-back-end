using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Commands.ReleaseLicense;

public record ReleaseLicenseCommand(int DetainId, string? Notes)
    : IRequest<Result<ReleaseLicenseResponse>>;

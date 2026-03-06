using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Commands.IssueLicenseFirstTime;

/// <summary>
/// Issues a driving license for the first time after all 3 tests are passed.
/// Takes the LDLA Id (not ApplicationId).
/// </summary>
public record IssueLicenseFirstTimeCommand(
    int LocalDrivingLicenseApplicationId,
    string? Notes)
    : IRequest<Result<IssueLicenseResponse>>;

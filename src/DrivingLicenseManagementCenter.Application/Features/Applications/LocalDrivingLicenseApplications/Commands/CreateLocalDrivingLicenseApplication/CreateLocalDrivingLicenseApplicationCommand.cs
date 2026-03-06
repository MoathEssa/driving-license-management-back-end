using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Commands.CreateLocalDrivingLicenseApplication;

public record CreateLocalDrivingLicenseApplicationCommand(
    int PersonId,
    int LicenseClassId)
    : IRequest<Result<CreateLocalDrivingLicenseApplicationResponse>>;

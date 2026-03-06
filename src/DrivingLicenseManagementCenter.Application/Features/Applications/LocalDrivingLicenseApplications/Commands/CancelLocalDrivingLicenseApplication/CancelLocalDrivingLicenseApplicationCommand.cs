using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Commands.CancelLocalDrivingLicenseApplication;

/// <summary>
/// Cancels a local driving license application.
/// Only applications with status <c>New</c> can be cancelled.
/// </summary>
/// <param name="ApplicationId">The parent Application ID (as shown in the table view).</param>
public record CancelLocalDrivingLicenseApplicationCommand(int ApplicationId)
    : IRequest<Result<bool>>;

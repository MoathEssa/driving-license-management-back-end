using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Commands.CancelLocalDrivingLicenseApplication;

public class CancelLocalDrivingLicenseApplicationCommandHandler(
    IApplicationRepository applicationRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<CancelLocalDrivingLicenseApplicationCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        CancelLocalDrivingLicenseApplicationCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Load the application
        var application = await applicationRepository.GetByIdAsync(
            request.ApplicationId, cancellationToken);

        if (application is null)
            return Result<bool>.NotFound("Application", request.ApplicationId);

        // 2. Only New applications can be cancelled
        if (application.ApplicationStatus == ApplicationStatus.Cancelled)
            return Result<bool>.BusinessRuleViolation(
                "ALREADY_CANCELLED",
                "This application has already been cancelled.");

        if (application.ApplicationStatus == ApplicationStatus.Completed)
            return Result<bool>.BusinessRuleViolation(
                "CANNOT_CANCEL_COMPLETED",
                "A completed application cannot be cancelled.");

        // 3. Apply the cancellation
        application.ApplicationStatus = ApplicationStatus.Cancelled;
        application.LastStatusDate    = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true, "Application cancelled successfully.");
    }
}

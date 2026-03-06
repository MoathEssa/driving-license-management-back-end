using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.ApplicationTypes.Commands.UpdateApplicationType;

public class UpdateApplicationTypeCommandHandler(
    IApplicationTypeRepository applicationTypeRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<UpdateApplicationTypeCommand, Result<ApplicationTypeDto>>
{
    public async Task<Result<ApplicationTypeDto>> Handle(
        UpdateApplicationTypeCommand request,
        CancellationToken cancellationToken)
    {
        var applicationType = await applicationTypeRepository.GetByIdAsync(
            request.ApplicationTypeId, cancellationToken);

        if (applicationType is null)
            return Result<ApplicationTypeDto>.NotFound("ApplicationType", request.ApplicationTypeId);

        applicationType.ApplicationTypeTitle = request.ApplicationTypeTitle;
        applicationType.ApplicationFees = request.ApplicationFees;

        applicationTypeRepository.Update(applicationType);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ApplicationTypeDto>.Success(new ApplicationTypeDto(
            applicationType.ApplicationTypeId,
            applicationType.ApplicationTypeTitle,
            applicationType.ApplicationFees));
    }
}

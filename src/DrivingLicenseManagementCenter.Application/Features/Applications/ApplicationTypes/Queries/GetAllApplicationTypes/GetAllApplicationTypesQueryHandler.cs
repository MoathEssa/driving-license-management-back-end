using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.ApplicationTypes.Queries.GetAllApplicationTypes;

public class GetAllApplicationTypesQueryHandler(IApplicationTypeRepository applicationTypeRepository)
    : IRequestHandler<GetAllApplicationTypesQuery, Result<IEnumerable<ApplicationTypeDto>>>
{
    public async Task<Result<IEnumerable<ApplicationTypeDto>>> Handle(
        GetAllApplicationTypesQuery request,
        CancellationToken cancellationToken)
    {
        var types = await applicationTypeRepository.FindAllAsync(
            orderBy: q => q.OrderBy(a => a.ApplicationTypeId),
            cancellationToken: cancellationToken);

        var dtos = types.Select(a => new ApplicationTypeDto(
            a.ApplicationTypeId,
            a.ApplicationTypeTitle,
            a.ApplicationFees));

        return Result<IEnumerable<ApplicationTypeDto>>.Success(dtos);
    }
}

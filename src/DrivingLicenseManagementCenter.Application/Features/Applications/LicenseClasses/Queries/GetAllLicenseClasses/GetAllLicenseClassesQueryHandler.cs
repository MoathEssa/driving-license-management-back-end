using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LicenseClasses.Queries.GetAllLicenseClasses;

public class GetAllLicenseClassesQueryHandler(ILicenseClassRepository licenseClassRepository)
    : IRequestHandler<GetAllLicenseClassesQuery, Result<IEnumerable<LicenseClassDto>>>
{
    public async Task<Result<IEnumerable<LicenseClassDto>>> Handle(
        GetAllLicenseClassesQuery request,
        CancellationToken cancellationToken)
    {
        var classes = await licenseClassRepository.FindAllAsync(
            orderBy: q => q.OrderBy(lc => lc.LicenseClassId),
            cancellationToken: cancellationToken);

        var dtos = classes.Select(lc => new LicenseClassDto(
            lc.LicenseClassId,
            lc.ClassName,
            lc.ClassDescription,
            lc.MinimumAllowedAge,
            lc.DefaultValidityLength,
            lc.ClassFees));

        return Result<IEnumerable<LicenseClassDto>>.Success(dtos);
    }
}

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Queries.GetAllLocalDrivingLicenseApplications;

public class GetAllLocalDrivingLicenseApplicationsQueryHandler(
    ILocalDrivingLicenseApplicationViewRepository viewRepository)
    : IRequestHandler<GetAllLocalDrivingLicenseApplicationsQuery,
        Result<IEnumerable<LocalDrivingLicenseApplicationViewDto>>>
{
    public async Task<Result<IEnumerable<LocalDrivingLicenseApplicationViewDto>>> Handle(
        GetAllLocalDrivingLicenseApplicationsQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await viewRepository.GetAllAsync(cancellationToken);

        var dtos = rows.Select(r => new LocalDrivingLicenseApplicationViewDto(
            r.LocalDrivingLicenseApplicationId,
            r.ApplicationId,
            r.DrivingClass,
            r.NationalNo,
            r.FullName,
            r.PassedTests,
            r.Status));

        return Result<IEnumerable<LocalDrivingLicenseApplicationViewDto>>.Success(dtos);
    }
}

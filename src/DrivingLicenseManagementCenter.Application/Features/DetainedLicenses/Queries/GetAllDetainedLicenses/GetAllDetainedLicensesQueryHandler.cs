using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Queries.GetAllDetainedLicenses;

public class GetAllDetainedLicensesQueryHandler(
    IDetainedLicenseRepository detainedLicenseRepository)
    : IRequestHandler<GetAllDetainedLicensesQuery, Result<IEnumerable<DetainedLicenseViewDto>>>
{
    public async Task<Result<IEnumerable<DetainedLicenseViewDto>>> Handle(
        GetAllDetainedLicensesQuery request,
        CancellationToken cancellationToken)
    {
        var views = await detainedLicenseRepository.GetAllViewAsync(cancellationToken);

        var dtos = views.Select(v => new DetainedLicenseViewDto(
            v.DetainId,
            v.LicenseId,
            v.DetainDate,
            v.FineFees,
            v.IsReleased,
            v.ReleaseDate,
            v.ReleaseApplicationId,
            v.DriverId,
            v.PersonId,
            v.FullName,
            v.NationalNo,
            v.ImagePath,
            v.LicenseApplicationId,
            v.ClassName,
            v.IsActive,
            v.IssueDate,
            v.ExpirationDate,
            v.LicensePaidFees,
            v.CreatedByUsername,
            v.ReleasedByUsername));

        return Result<IEnumerable<DetainedLicenseViewDto>>.Success(dtos);
    }
}

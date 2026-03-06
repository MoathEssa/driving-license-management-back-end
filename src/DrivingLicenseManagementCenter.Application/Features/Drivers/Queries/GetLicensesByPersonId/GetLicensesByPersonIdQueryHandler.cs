using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicensesByPersonId;

public class GetLicensesByPersonIdQueryHandler(ILicenseRepository licenseRepository)
    : IRequestHandler<GetLicensesByPersonIdQuery, Result<IEnumerable<DriverLicenseDto>>>
{
    public async Task<Result<IEnumerable<DriverLicenseDto>>> Handle(
        GetLicensesByPersonIdQuery request,
        CancellationToken cancellationToken)
    {
        var views = await licenseRepository.GetViewsByPersonIdAsync(
            request.PersonId, cancellationToken);

        var dtos = views.Select(v => new DriverLicenseDto(
            v.LicenseId,
            v.ClassName,
            v.IssueDate,
            v.ExpirationDate,
            v.IsActive,
            (int)v.IssueReason,
            v.IsDetained,
            v.LicenseNotes,
            v.LicensePaidFees));

        return Result<IEnumerable<DriverLicenseDto>>.Success(dtos);
    }
}

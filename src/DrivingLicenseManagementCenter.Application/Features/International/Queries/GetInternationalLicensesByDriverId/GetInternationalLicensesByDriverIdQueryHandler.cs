using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.International;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.International.Queries.GetInternationalLicensesByDriverId;

public class GetInternationalLicensesByDriverIdQueryHandler(
    IInternationalLicenseRepository internationalLicenseRepository)
    : IRequestHandler<GetInternationalLicensesByDriverIdQuery, Result<IEnumerable<InternationalLicenseViewDto>>>
{
    public async Task<Result<IEnumerable<InternationalLicenseViewDto>>> Handle(
        GetInternationalLicensesByDriverIdQuery request,
        CancellationToken cancellationToken)
    {
        var views = await internationalLicenseRepository
            .GetByDriverIdAsync(request.DriverId, cancellationToken);

        var dtos = views.Select(v => new InternationalLicenseViewDto(
            v.InternationalLicenseId,
            v.ApplicationId,
            v.LocalLicenseId,
            v.LocalApplicationId,
            v.IssueDate,
            v.ExpirationDate,
            v.IsActive,
            v.PaidFees,
            v.DriverId,
            v.FullName,
            v.NationalNo,
            v.ImagePath,
            v.LocalLicenseClass,
            v.IsDetained,
            v.CreatedByUsername));

        return Result<IEnumerable<InternationalLicenseViewDto>>.Success(dtos);
    }
}

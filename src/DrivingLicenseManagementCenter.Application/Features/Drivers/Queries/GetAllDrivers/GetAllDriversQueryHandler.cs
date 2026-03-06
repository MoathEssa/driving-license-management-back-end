using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetAllDrivers;

public class GetAllDriversQueryHandler(IDriverRepository driverRepository)
    : IRequestHandler<GetAllDriversQuery, Result<IEnumerable<DriverDto>>>
{
    public async Task<Result<IEnumerable<DriverDto>>> Handle(
        GetAllDriversQuery request,
        CancellationToken cancellationToken)
    {
        var views = await driverRepository.GetAllViewAsync(cancellationToken);

        var dtos = views.Select(v => new DriverDto(
            v.DriverId,
            v.PersonId,
            v.FullName,
            v.NationalNo,
            v.DateOfBirth,
            v.Gender.HasValue ? (int)v.Gender.Value : null,
            v.ImagePath,
            v.CreatedDate,
            v.Address,
            v.Phone,
            v.Email,
            v.Nationality));

        return Result<IEnumerable<DriverDto>>.Success(dtos);
    }
}

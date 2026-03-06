using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetDriverLicenses;

public class GetDriverLicensesQueryHandler(
    IDriverRepository driverRepository,
    ILicenseRepository licenseRepository)
    : IRequestHandler<GetDriverLicensesQuery, Result<IEnumerable<DriverLicenseDto>>>
{
    public async Task<Result<IEnumerable<DriverLicenseDto>>> Handle(
        GetDriverLicensesQuery request,
        CancellationToken cancellationToken)
    {
        var driver = await driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null)
            return Result<IEnumerable<DriverLicenseDto>>.NotFound("Driver", request.DriverId);

        var licenses = await licenseRepository.GetByDriverIdAsync(request.DriverId, cancellationToken);

        var dtos = licenses.Select(l => new DriverLicenseDto(
            l.LicenseId,
            l.LicenseClass.ClassName,
            l.IssueDate,
            l.ExpirationDate,
            l.IsActive,
            (int)l.IssueReason,
            l.DetainedLicenses?.Any(dl => !dl.IsReleased) ?? false,
            l.Notes,
            l.PaidFees));

        return Result<IEnumerable<DriverLicenseDto>>.Success(dtos);
    }
}

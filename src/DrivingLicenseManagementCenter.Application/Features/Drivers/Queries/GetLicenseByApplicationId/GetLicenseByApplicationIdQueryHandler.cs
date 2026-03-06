using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseByApplicationId;

public class GetLicenseByApplicationIdQueryHandler(ILicenseRepository licenseRepository)
    : IRequestHandler<GetLicenseByApplicationIdQuery, Result<LicenseDetailsDto>>
{
    public async Task<Result<LicenseDetailsDto>> Handle(
        GetLicenseByApplicationIdQuery request,
        CancellationToken cancellationToken)
    {
        var v = await licenseRepository.GetViewByApplicationIdAsync(
            request.ApplicationId, cancellationToken);

        if (v is null)
            return Result<LicenseDetailsDto>.NotFound(
                "License for Application", request.ApplicationId);

        return Result<LicenseDetailsDto>.Success(new LicenseDetailsDto(
            v.LicenseId,
            v.ApplicationId,
            v.IsActive,
            (int)v.IssueReason,
            v.IssueDate,
            v.ExpirationDate,
            v.LicenseNotes,
            v.LicensePaidFees,
            v.DriverId,
            v.DriverSince,
            v.PersonId,
            v.FullName,
            v.NationalNo,
            v.DateOfBirth,
            v.Gender.HasValue ? (int)v.Gender.Value : null,
            v.Address,
            v.Phone,
            v.Email,
            v.ImagePath,
            v.Nationality,
            v.ClassName,
            v.ClassDescription,
            v.IsDetained,
            v.CreatedByUsername));
    }
}

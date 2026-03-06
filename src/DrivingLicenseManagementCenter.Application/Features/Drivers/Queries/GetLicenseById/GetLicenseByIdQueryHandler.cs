using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Drivers.Queries.GetLicenseById;

public class GetLicenseByIdQueryHandler(ILicenseRepository licenseRepository)
    : IRequestHandler<GetLicenseByIdQuery, Result<LicenseDetailsDto>>
{
    public async Task<Result<LicenseDetailsDto>> Handle(
        GetLicenseByIdQuery request,
        CancellationToken cancellationToken)
    {
        var v = await licenseRepository.GetViewByIdAsync(request.LicenseId, cancellationToken);

        if (v is null)
            return Result<LicenseDetailsDto>.NotFound("License", request.LicenseId);

        return Result<LicenseDetailsDto>.Success(MapToDto(v));
    }

    private static LicenseDetailsDto MapToDto(Domain.Entities.LicenseDetailsView v) => new(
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
        v.CreatedByUsername);
}

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.International;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.International.Queries.GetInternationalLicensesByDriverId;

public record GetInternationalLicensesByDriverIdQuery(int DriverId)
    : IRequest<Result<IEnumerable<InternationalLicenseViewDto>>>;

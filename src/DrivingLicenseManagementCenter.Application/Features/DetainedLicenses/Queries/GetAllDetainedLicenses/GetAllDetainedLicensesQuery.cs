using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Queries.GetAllDetainedLicenses;

public record GetAllDetainedLicensesQuery : IRequest<Result<IEnumerable<DetainedLicenseViewDto>>>;

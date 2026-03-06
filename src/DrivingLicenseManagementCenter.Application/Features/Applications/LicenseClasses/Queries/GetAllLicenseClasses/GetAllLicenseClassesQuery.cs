using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LicenseClasses.Queries.GetAllLicenseClasses;

public record GetAllLicenseClassesQuery : IRequest<Result<IEnumerable<LicenseClassDto>>>;

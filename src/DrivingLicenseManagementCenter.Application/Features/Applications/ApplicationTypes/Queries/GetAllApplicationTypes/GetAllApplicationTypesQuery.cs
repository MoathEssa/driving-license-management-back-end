using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.ApplicationTypes.Queries.GetAllApplicationTypes;

public record GetAllApplicationTypesQuery : IRequest<Result<IEnumerable<ApplicationTypeDto>>>;

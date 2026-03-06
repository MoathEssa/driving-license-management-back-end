using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Queries.GetLocalDrivingLicenseApplicationDetails;

/// <summary>
/// Returns details for a single LDLA by its ApplicationId (the parent Application table PK).
/// </summary>
public record GetLocalDrivingLicenseApplicationDetailsQuery(int ApplicationId)
    : IRequest<Result<LocalDrivingLicenseApplicationDetailsDto>>;

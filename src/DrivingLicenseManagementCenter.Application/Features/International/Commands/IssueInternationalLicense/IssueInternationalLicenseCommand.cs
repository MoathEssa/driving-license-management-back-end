using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.International.Commands.IssueInternationalLicense;

/// <summary>
/// Issues a new international driving license based on an existing active Class 3 local license.
/// </summary>
public record IssueInternationalLicenseCommand(int LocalLicenseId)
    : IRequest<Result<IssueInternationalLicenseResponse>>;

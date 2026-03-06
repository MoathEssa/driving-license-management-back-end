using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.ApplicationTypes.Commands.UpdateApplicationType;

public record UpdateApplicationTypeCommand(
    int ApplicationTypeId,
    string ApplicationTypeTitle,
    decimal ApplicationFees) : IRequest<Result<ApplicationTypeDto>>;

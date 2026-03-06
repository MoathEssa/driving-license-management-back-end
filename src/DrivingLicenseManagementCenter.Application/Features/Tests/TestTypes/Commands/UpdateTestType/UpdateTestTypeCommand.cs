using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestTypes.Commands.UpdateTestType;

public record UpdateTestTypeCommand(
    int TestTypeId,
    string TestTypeTitle,
    string? TestTypeDescription,
    decimal TestTypeFees) : IRequest<Result<TestTypeDto>>;

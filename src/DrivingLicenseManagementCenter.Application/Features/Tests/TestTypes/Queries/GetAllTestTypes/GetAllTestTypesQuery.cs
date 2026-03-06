using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestTypes.Queries.GetAllTestTypes;

public record GetAllTestTypesQuery : IRequest<Result<IEnumerable<TestTypeDto>>>;

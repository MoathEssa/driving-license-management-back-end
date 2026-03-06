using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Queries.GetTestAppointmentsByType;

/// <summary>
/// Returns all test appointments for a given LDLA + test type.
/// </summary>
public record GetTestAppointmentsByTypeQuery(
    int LocalDrivingLicenseApplicationId,
    int TestTypeId)
    : IRequest<Result<IEnumerable<TestAppointmentDto>>>;

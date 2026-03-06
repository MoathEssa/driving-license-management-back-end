using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Commands.TakeTest;

public record TakeTestCommand(
    int TestAppointmentId,
    bool TestResult,
    string? Notes)
    : IRequest<Result<TakeTestResponse>>;

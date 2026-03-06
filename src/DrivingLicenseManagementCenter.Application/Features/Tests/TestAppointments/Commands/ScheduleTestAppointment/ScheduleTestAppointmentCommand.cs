using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Commands.ScheduleTestAppointment;

public record ScheduleTestAppointmentCommand(
    int LocalDrivingLicenseApplicationId,
    int TestTypeId,
    DateTime AppointmentDate)
    : IRequest<Result<ScheduleTestAppointmentResponse>>;

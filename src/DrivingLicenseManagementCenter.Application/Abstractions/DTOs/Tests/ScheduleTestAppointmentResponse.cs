namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;

public record ScheduleTestAppointmentResponse(
    int TestAppointmentId,
    int TestTypeId,
    int LocalDrivingLicenseApplicationId,
    DateTime AppointmentDate,
    decimal PaidFees,
    int? RetakeTestApplicationId,
    decimal? RetakeTestApplicationFees);

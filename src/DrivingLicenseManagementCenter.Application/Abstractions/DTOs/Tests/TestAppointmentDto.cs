namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;

/// <summary>
/// DTO for a test appointment row in the appointments table.
/// </summary>
public record TestAppointmentDto(
    int TestAppointmentId,
    DateTime AppointmentDate,
    decimal PaidFees,
    bool IsLocked,
    int? RetakeTestApplicationId,
    bool? TestResult,
    string? TestNotes);

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;

public record TakeTestResponse(
    int TestId,
    int TestAppointmentId,
    bool TestResult,
    string? Notes);

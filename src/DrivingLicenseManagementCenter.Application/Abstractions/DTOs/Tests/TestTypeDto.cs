namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;

public record TestTypeDto(
    int TestTypeId,
    string TestTypeTitle,
    string? TestTypeDescription,
    decimal TestTypeFees);

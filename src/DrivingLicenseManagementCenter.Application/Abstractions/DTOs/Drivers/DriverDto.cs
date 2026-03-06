namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;

public record DriverDto(
    int DriverId,
    int PersonId,
    string FullName,
    string? NationalNo,
    DateOnly? DateOfBirth,
    int? Gender,
    string? ImagePath,
    DateTime CreatedDate,
    string? Address = null,
    string? Phone = null,
    string? Email = null,
    string? Nationality = null);

namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;

public record PersonDto(
    int PersonId,
    string? NationalNo,
    string FirstName,
    string? SecondName,
    string? ThirdName,
    string LastName,
    string FullName,
    DateOnly? DateOfBirth,
    int? Gender,
    string? Email,
    string? Phone,
    string? Address,
    int? NationalityCountryId,
    string? ImagePath);

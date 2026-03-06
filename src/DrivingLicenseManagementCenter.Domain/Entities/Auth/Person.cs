using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Domain.Entities.Auth;

/// <summary>
/// Person entity - represents a person who may or may not be a user
/// </summary>
public class Person
{
    public int PersonId { get; set; }

    public string? NationalNo { get; set; }

    public required string FirstName { get; set; }
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }
    public required string LastName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public Gender? Gender { get; set; }

    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? ImagePath { get; set; }

    // FK
    public int? NationalityCountryId { get; set; }

    // Navigation Properties
    public Country? NationalityCountry { get; set; }
    public ApplicationUser? User { get; set; }
    public Driver? Driver { get; set; }
    public ICollection<Application> Applications { get; set; } = [];
}

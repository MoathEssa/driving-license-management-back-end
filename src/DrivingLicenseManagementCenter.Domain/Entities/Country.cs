namespace DrivingLicenseManagementCenter.Domain.Entities;

public class Country
{
    public int CountryId { get; set; }
    public required string CountryName { get; set; }

    // Navigation
    public ICollection<Auth.Person> People { get; set; } = [];
}

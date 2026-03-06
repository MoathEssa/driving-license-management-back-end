using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class Driver
{
    public int DriverId { get; set; }

    // FK
    public int PersonId { get; set; }
    public int CreatedByUserId { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public Person Person { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public ICollection<License> Licenses { get; set; } = [];
}

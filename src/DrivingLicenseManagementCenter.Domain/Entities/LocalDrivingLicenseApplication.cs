namespace DrivingLicenseManagementCenter.Domain.Entities;

public class LocalDrivingLicenseApplication
{
    public int LocalDrivingLicenseApplicationId { get; set; }

    // FK
    public int ApplicationId { get; set; }
    public int LicenseClassId { get; set; }

    // Navigation
    public Application Application { get; set; } = null!;
    public LicenseClass LicenseClass { get; set; } = null!;
    public ICollection<TestAppointment> TestAppointments { get; set; } = [];
}

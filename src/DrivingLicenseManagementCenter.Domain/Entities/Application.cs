using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class Application
{
    public int ApplicationId { get; set; }

    // FK
    public int ApplicantPersonId { get; set; }
    public int ApplicationTypeId { get; set; }
    public int CreatedByUserId { get; set; }

    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public ApplicationStatus ApplicationStatus { get; set; } = ApplicationStatus.New;
    public DateTime LastStatusDate { get; set; } = DateTime.UtcNow;
    public decimal PaidFees { get; set; }

    // Navigation
    public Person ApplicantPerson { get; set; } = null!;
    public ApplicationType ApplicationType { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public LocalDrivingLicenseApplication? LocalDrivingLicenseApplication { get; set; }
    public License? License { get; set; }
    public InternationalLicense? InternationalLicense { get; set; }
    public ICollection<TestAppointment> RetakeTestAppointments { get; set; } = [];
    public ICollection<DetainedLicense> ReleaseDetainedLicenses { get; set; } = [];
}

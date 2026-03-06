using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class TestAppointment
{
    public int TestAppointmentId { get; set; }

    // FK
    public int TestTypeId { get; set; }
    public int LocalDrivingLicenseApplicationId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? RetakeTestApplicationId { get; set; }

    public DateTime AppointmentDate { get; set; }
    public decimal PaidFees { get; set; }
    public bool IsLocked { get; set; }

    // Navigation
    public TestType TestType { get; set; } = null!;
    public LocalDrivingLicenseApplication LocalDrivingLicenseApplication { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
    public Application? RetakeTestApplication { get; set; }
    public Test? Test { get; set; }
}

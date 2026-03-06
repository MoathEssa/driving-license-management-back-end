using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Domain.Entities;

public class Test
{
    public int TestId { get; set; }

    // FK
    public int TestAppointmentId { get; set; }
    public int CreatedByUserId { get; set; }

    public bool TestResult { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public TestAppointment TestAppointment { get; set; } = null!;
    public ApplicationUser CreatedByUser { get; set; } = null!;
}

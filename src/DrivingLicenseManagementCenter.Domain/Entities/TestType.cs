namespace DrivingLicenseManagementCenter.Domain.Entities;

public class TestType
{
    public int TestTypeId { get; set; }
    public required string TestTypeTitle { get; set; }
    public string? TestTypeDescription { get; set; }
    public decimal TestTypeFees { get; set; }

    // Navigation
    public ICollection<TestAppointment> TestAppointments { get; set; } = [];
}

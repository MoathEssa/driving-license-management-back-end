namespace DrivingLicenseManagementCenter.Domain.Entities;

public class ApplicationType
{
    public int ApplicationTypeId { get; set; }
    public required string ApplicationTypeTitle { get; set; }
    public decimal ApplicationFees { get; set; }

    // Navigation
    public ICollection<Application> Applications { get; set; } = [];
}

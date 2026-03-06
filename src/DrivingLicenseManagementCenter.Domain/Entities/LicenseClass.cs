namespace DrivingLicenseManagementCenter.Domain.Entities;

public class LicenseClass
{
    public int LicenseClassId { get; set; }
    public required string ClassName { get; set; }
    public string? ClassDescription { get; set; }
    public byte MinimumAllowedAge { get; set; }
    public byte DefaultValidityLength { get; set; }
    public decimal ClassFees { get; set; }

    // Navigation
    public ICollection<LocalDrivingLicenseApplication> LocalDrivingLicenseApplications { get; set; } = [];
    public ICollection<License> Licenses { get; set; } = [];
}

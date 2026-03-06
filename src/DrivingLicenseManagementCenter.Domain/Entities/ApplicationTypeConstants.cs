namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Well-known application type IDs that must match the seeded data in ApplicationTypes table.
/// </summary>
public static class ApplicationTypeConstants
{
    /// <summary>ApplicationTypeId for "New Local Driving License".</summary>
    public const int NewLocalDrivingLicense = 1;

    /// <summary>ApplicationTypeId for "Renew Driving License".</summary>
    public const int RenewDrivingLicense = 2;

    /// <summary>ApplicationTypeId for "Replacement for Lost/Damaged License".</summary>
    public const int ReplacementLicense = 3;

    /// <summary>ApplicationTypeId for "Release Detained Driving License".</summary>
    public const int ReleaseDetainedLicense = 4;

    /// <summary>ApplicationTypeId for "Driving Test".</summary>
    public const int DrivingTest = 5;

    /// <summary>ApplicationTypeId for "New International License".</summary>
    public const int NewInternationalLicense = 6;

    /// <summary>ApplicationTypeId for "Retake Test".</summary>
    public const int RetakeTest = 7;
}

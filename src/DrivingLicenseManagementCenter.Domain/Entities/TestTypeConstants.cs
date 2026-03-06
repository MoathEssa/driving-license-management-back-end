namespace DrivingLicenseManagementCenter.Domain.Entities;

/// <summary>
/// Well-known test type IDs that must match the seeded data in TestTypes table.
/// </summary>
public static class TestTypeConstants
{
    /// <summary>Vision test (1st – always available).</summary>
    public const int Vision = 1;

    /// <summary>Written / theory test (2nd – unlocked after Vision passes).</summary>
    public const int Written = 2;

    /// <summary>Practical / street test (3rd – unlocked after Written passes).</summary>
    public const int Practical = 3;
}

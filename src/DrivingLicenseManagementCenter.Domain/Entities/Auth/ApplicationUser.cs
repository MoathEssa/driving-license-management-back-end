using Microsoft.AspNetCore.Identity;

namespace DrivingLicenseManagementCenter.Domain.Entities.Auth;

/// <summary>
/// Custom application user extending ASP.NET Identity
/// Each user must be associated with a person
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Foreign key to Person - required (each user must be a person)
    /// </summary>
    public int PersonId { get; set; }

    // Navigation Properties

    /// <summary>
    /// The person associated with this user (required)
    /// </summary>
    public Person Person { get; set; } = null!;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}

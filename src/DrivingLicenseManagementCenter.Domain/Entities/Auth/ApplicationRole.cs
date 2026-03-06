using Microsoft.AspNetCore.Identity;

namespace DrivingLicenseManagementCenter.Domain.Entities.Auth;

/// <summary>
/// Custom application role extending ASP.NET Identity
/// </summary>
public class ApplicationRole : IdentityRole<int>
{
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationRole() : base()
    {
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
    }
}

using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations.Auth;

public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.Property(r => r.Description)
            .HasMaxLength(256);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        // Seed default roles
        builder.HasData(
            new ApplicationRole("Admin") { Id = 1, NormalizedName = "ADMIN", Description = "Administrator role", CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new ApplicationRole("User") { Id = 2, NormalizedName = "USER", Description = "Standard user role", CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}

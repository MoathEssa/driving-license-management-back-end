using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class LocalDrivingLicenseApplicationConfiguration
    : IEntityTypeConfiguration<LocalDrivingLicenseApplication>
{
    public void Configure(EntityTypeBuilder<LocalDrivingLicenseApplication> builder)
    {
        builder.HasKey(l => l.LocalDrivingLicenseApplicationId);

        // LDLA <-> Application (1:1)
        builder.HasOne(l => l.Application)
            .WithOne(a => a.LocalDrivingLicenseApplication)
            .HasForeignKey<LocalDrivingLicenseApplication>(l => l.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        // LDLA -> LicenseClass
        builder.HasOne(l => l.LicenseClass)
            .WithMany(lc => lc.LocalDrivingLicenseApplications)
            .HasForeignKey(l => l.LicenseClassId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

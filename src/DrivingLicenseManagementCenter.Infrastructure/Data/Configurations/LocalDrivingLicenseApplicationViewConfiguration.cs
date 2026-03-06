using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class LocalDrivingLicenseApplicationViewConfiguration
    : IEntityTypeConfiguration<LocalDrivingLicenseApplicationView>
{
    public void Configure(EntityTypeBuilder<LocalDrivingLicenseApplicationView> builder)
    {
        builder.HasNoKey()
            .ToView("vw_LocalDrivingLicenseApplicationsWithPassedTests");

        builder.Property(v => v.LocalDrivingLicenseApplicationId).HasColumnName("LocalDrivingLicenseApplicationId");
        builder.Property(v => v.ApplicationId).HasColumnName("ApplicationId");
        builder.Property(v => v.DrivingClass).HasColumnName("DrivingClass");
        builder.Property(v => v.NationalNo).HasColumnName("NationalNo");
        builder.Property(v => v.FullName).HasColumnName("FullName");
        builder.Property(v => v.PassedTests).HasColumnName("PassedTests");
        builder.Property(v => v.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint");
    }
}

using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class LicenseConfiguration : IEntityTypeConfiguration<License>
{
    public void Configure(EntityTypeBuilder<License> builder)
    {
        builder.HasKey(l => l.LicenseId);

        builder.Property(l => l.IssueDate)
            .IsRequired();

        builder.Property(l => l.ExpirationDate)
            .IsRequired();

        builder.Property(l => l.Notes)
            .HasMaxLength(500);

        builder.Property(l => l.PaidFees)
            .HasColumnType("smallmoney");

        builder.Property(l => l.IssueReason)
            .HasColumnType("tinyint");

        // License -> Application
        builder.HasOne(l => l.Application)
            .WithOne(a => a.License)
            .HasForeignKey<License>(l => l.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        // License -> Driver
        builder.HasOne(l => l.Driver)
            .WithMany(d => d.Licenses)
            .HasForeignKey(l => l.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // License -> LicenseClass
        builder.HasOne(l => l.LicenseClass)
            .WithMany(lc => lc.Licenses)
            .HasForeignKey(l => l.LicenseClassId)
            .OnDelete(DeleteBehavior.Restrict);

        // License -> CreatedByUser
        builder.HasOne(l => l.CreatedByUser)
            .WithMany()
            .HasForeignKey(l => l.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

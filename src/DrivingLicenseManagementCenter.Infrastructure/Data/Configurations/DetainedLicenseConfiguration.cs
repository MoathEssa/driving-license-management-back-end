using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class DetainedLicenseConfiguration : IEntityTypeConfiguration<DetainedLicense>
{
    public void Configure(EntityTypeBuilder<DetainedLicense> builder)
    {
        builder.HasKey(dl => dl.DetainId);

        builder.Property(dl => dl.DetainDate)
            .IsRequired();

        builder.Property(dl => dl.FineFees)
            .HasColumnType("smallmoney");

        // DetainedLicense -> License
        builder.HasOne(dl => dl.License)
            .WithMany(l => l.DetainedLicenses)
            .HasForeignKey(dl => dl.LicenseId)
            .OnDelete(DeleteBehavior.Restrict);

        // DetainedLicense -> CreatedByUser
        builder.HasOne(dl => dl.CreatedByUser)
            .WithMany()
            .HasForeignKey(dl => dl.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // DetainedLicense -> ReleasedByUser (nullable)
        builder.HasOne(dl => dl.ReleasedByUser)
            .WithMany()
            .HasForeignKey(dl => dl.ReleasedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // DetainedLicense -> ReleaseApplication (nullable)
        builder.HasOne(dl => dl.ReleaseApplication)
            .WithMany(a => a.ReleaseDetainedLicenses)
            .HasForeignKey(dl => dl.ReleaseApplicationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

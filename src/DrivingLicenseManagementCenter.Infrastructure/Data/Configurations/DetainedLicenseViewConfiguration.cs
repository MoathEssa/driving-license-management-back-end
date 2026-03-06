using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class DetainedLicenseViewConfiguration : IEntityTypeConfiguration<DetainedLicenseView>
{
    public void Configure(EntityTypeBuilder<DetainedLicenseView> builder)
    {
        builder.HasNoKey()
            .ToView("vw_DetainedLicenseDetails");

        builder.Property(v => v.DetainId).HasColumnName("DetainId");
        builder.Property(v => v.LicenseId).HasColumnName("LicenseId");
        builder.Property(v => v.DetainDate).HasColumnName("DetainDate");
        builder.Property(v => v.FineFees).HasColumnName("FineFees").HasColumnType("smallmoney");
        builder.Property(v => v.IsReleased).HasColumnName("IsReleased");
        builder.Property(v => v.ReleaseDate).HasColumnName("ReleaseDate");
        builder.Property(v => v.ReleaseApplicationId).HasColumnName("ReleaseApplicationId");

        builder.Property(v => v.DriverId).HasColumnName("DriverId");
        builder.Property(v => v.PersonId).HasColumnName("PersonId");
        builder.Property(v => v.FullName).HasColumnName("FullName");
        builder.Property(v => v.NationalNo).HasColumnName("NationalNo");
        builder.Property(v => v.ImagePath).HasColumnName("ImagePath");

        builder.Property(v => v.LicenseApplicationId).HasColumnName("LicenseApplicationId");
        builder.Property(v => v.ClassName).HasColumnName("ClassName");
        builder.Property(v => v.IsActive).HasColumnName("IsActive");
        builder.Property(v => v.IssueDate).HasColumnName("IssueDate");
        builder.Property(v => v.ExpirationDate).HasColumnName("ExpirationDate");
        builder.Property(v => v.LicensePaidFees).HasColumnName("LicensePaidFees").HasColumnType("smallmoney");

        builder.Property(v => v.CreatedByUsername).HasColumnName("CreatedByUsername");
        builder.Property(v => v.ReleasedByUsername).HasColumnName("ReleasedByUsername");
    }
}

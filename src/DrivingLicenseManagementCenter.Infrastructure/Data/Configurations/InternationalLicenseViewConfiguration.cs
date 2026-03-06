using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class InternationalLicenseViewConfiguration : IEntityTypeConfiguration<InternationalLicenseView>
{
    public void Configure(EntityTypeBuilder<InternationalLicenseView> builder)
    {
        builder.HasNoKey()
            .ToView("vw_InternationalLicenseDetails");

        builder.Property(v => v.InternationalLicenseId).HasColumnName("InternationalLicenseId");
        builder.Property(v => v.ApplicationId).HasColumnName("ApplicationId");
        builder.Property(v => v.LocalLicenseId).HasColumnName("LocalLicenseId");
        builder.Property(v => v.IssueDate).HasColumnName("IssueDate");
        builder.Property(v => v.ExpirationDate).HasColumnName("ExpirationDate");
        builder.Property(v => v.IsActive).HasColumnName("IsActive");
        builder.Property(v => v.PaidFees).HasColumnName("PaidFees").HasColumnType("decimal(18,2)");

        builder.Property(v => v.LocalApplicationId).HasColumnName("LocalApplicationId");

        builder.Property(v => v.DriverId).HasColumnName("DriverId");
        builder.Property(v => v.FullName).HasColumnName("FullName");
        builder.Property(v => v.NationalNo).HasColumnName("NationalNo");
        builder.Property(v => v.ImagePath).HasColumnName("ImagePath");
        builder.Property(v => v.LocalLicenseClass).HasColumnName("LocalLicenseClass");
        builder.Property(v => v.IsDetained).HasColumnName("IsDetained");

        builder.Property(v => v.CreatedByUsername).HasColumnName("CreatedByUsername");
    }
}

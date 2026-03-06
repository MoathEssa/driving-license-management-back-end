using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class LicenseClassConfiguration : IEntityTypeConfiguration<LicenseClass>
{
    public void Configure(EntityTypeBuilder<LicenseClass> builder)
    {
        builder.HasKey(lc => lc.LicenseClassId);

        builder.Property(lc => lc.ClassName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(lc => lc.ClassDescription)
            .HasMaxLength(500);

        builder.Property(lc => lc.ClassFees)
            .HasColumnType("smallmoney");
    }
}

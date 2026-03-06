using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class ApplicationTypeConfiguration : IEntityTypeConfiguration<ApplicationType>
{
    public void Configure(EntityTypeBuilder<ApplicationType> builder)
    {
        builder.HasKey(at => at.ApplicationTypeId);

        builder.Property(at => at.ApplicationTypeTitle)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(at => at.ApplicationFees)
            .HasColumnType("smallmoney");
    }
}

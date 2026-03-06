using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class TestTypeConfiguration : IEntityTypeConfiguration<TestType>
{
    public void Configure(EntityTypeBuilder<TestType> builder)
    {
        builder.HasKey(tt => tt.TestTypeId);

        builder.Property(tt => tt.TestTypeTitle)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(tt => tt.TestTypeDescription)
            .HasMaxLength(500);

        builder.Property(tt => tt.TestTypeFees)
            .HasColumnType("smallmoney");
    }
}

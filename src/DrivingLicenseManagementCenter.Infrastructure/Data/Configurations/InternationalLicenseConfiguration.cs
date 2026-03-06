using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class InternationalLicenseConfiguration : IEntityTypeConfiguration<InternationalLicense>
{
    public void Configure(EntityTypeBuilder<InternationalLicense> builder)
    {
        builder.HasKey(il => il.InternationalLicenseId);

        builder.Property(il => il.PaidFees)
            .HasColumnType("decimal(18,2)");

        // FK → Application (1-to-1)
        builder.HasOne(il => il.Application)
            .WithOne(a => a.InternationalLicense)
            .HasForeignKey<InternationalLicense>(il => il.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        // FK → License (local license used to issue international)
        builder.HasOne(il => il.LocalLicense)
            .WithMany()
            .HasForeignKey(il => il.LocalLicenseId)
            .OnDelete(DeleteBehavior.Restrict);

        // FK → User
        builder.HasOne(il => il.CreatedByUser)
            .WithMany()
            .HasForeignKey(il => il.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

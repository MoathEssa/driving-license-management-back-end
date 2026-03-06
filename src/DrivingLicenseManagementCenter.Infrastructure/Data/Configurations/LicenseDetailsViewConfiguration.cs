using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class LicenseDetailsViewConfiguration
    : IEntityTypeConfiguration<LicenseDetailsView>
{
    public void Configure(EntityTypeBuilder<LicenseDetailsView> builder)
    {
        builder.HasNoKey()
            .ToView("vw_LicenseDetails");

        builder.Property(v => v.LicenseId).HasColumnName("LicenseId");
        builder.Property(v => v.ApplicationId).HasColumnName("ApplicationId");
        builder.Property(v => v.LicensePaidFees).HasColumnName("LicensePaidFees").HasColumnType("decimal(18,2)");
        builder.Property(v => v.IsActive).HasColumnName("IsActive");
        builder.Property(v => v.IssueReason).HasColumnName("IssueReason").HasConversion<byte>();
        builder.Property(v => v.IssueDate).HasColumnName("IssueDate");
        builder.Property(v => v.ExpirationDate).HasColumnName("ExpirationDate");
        builder.Property(v => v.LicenseNotes).HasColumnName("LicenseNotes");

        builder.Property(v => v.DriverId).HasColumnName("DriverId");
        builder.Property(v => v.DriverSince).HasColumnName("DriverSince");

        builder.Property(v => v.PersonId).HasColumnName("PersonId");
        builder.Property(v => v.NationalNo).HasColumnName("NationalNo");
        builder.Property(v => v.FullName).HasColumnName("FullName");
        builder.Property(v => v.DateOfBirth).HasColumnName("DateOfBirth");
        builder.Property(v => v.Gender).HasColumnName("Gender");
        builder.Property(v => v.Address).HasColumnName("Address");
        builder.Property(v => v.Phone).HasColumnName("Phone");
        builder.Property(v => v.Email).HasColumnName("Email");
        builder.Property(v => v.ImagePath).HasColumnName("ImagePath");
        builder.Property(v => v.Nationality).HasColumnName("Nationality");

        builder.Property(v => v.ClassName).HasColumnName("ClassName");
        builder.Property(v => v.ClassDescription).HasColumnName("ClassDescription");

        builder.Property(v => v.IsDetained).HasColumnName("IsDetained");
        builder.Property(v => v.CreatedByUsername).HasColumnName("CreatedByUsername");
    }
}

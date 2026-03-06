using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class DriverViewConfiguration : IEntityTypeConfiguration<DriverView>
{
    public void Configure(EntityTypeBuilder<DriverView> builder)
    {
        builder.HasNoKey()
            .ToView("vw_DriverDetails");

        builder.Property(v => v.DriverId).HasColumnName("DriverId");
        builder.Property(v => v.PersonId).HasColumnName("PersonId");
        builder.Property(v => v.CreatedDate).HasColumnName("CreatedDate");

        builder.Property(v => v.FullName).HasColumnName("FullName");
        builder.Property(v => v.NationalNo).HasColumnName("NationalNo");
        builder.Property(v => v.DateOfBirth).HasColumnName("DateOfBirth");
        builder.Property(v => v.Gender).HasColumnName("Gender");
        builder.Property(v => v.Address).HasColumnName("Address");
        builder.Property(v => v.Phone).HasColumnName("Phone");
        builder.Property(v => v.Email).HasColumnName("Email");
        builder.Property(v => v.ImagePath).HasColumnName("ImagePath");
        builder.Property(v => v.Nationality).HasColumnName("Nationality");
    }
}

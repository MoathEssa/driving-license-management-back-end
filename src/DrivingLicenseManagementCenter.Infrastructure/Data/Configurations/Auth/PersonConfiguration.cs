using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations.Auth;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasKey(p => p.PersonId);

        builder.Property(p => p.NationalNo)
            .HasMaxLength(20);

        builder.HasIndex(p => p.NationalNo)
            .IsUnique()
            .HasFilter("[NationalNo] IS NOT NULL");

        builder.Property(p => p.FirstName)
            .IsRequired()
            .HasMaxLength(26);

        builder.Property(p => p.SecondName)
            .HasMaxLength(26);

        builder.Property(p => p.ThirdName)
            .HasMaxLength(26);

        builder.Property(p => p.LastName)
            .IsRequired()
            .HasMaxLength(26);

        builder.Property(p => p.Address)
            .HasMaxLength(500);

        builder.Property(p => p.Phone)
            .HasMaxLength(26);

        builder.Property(p => p.Email)
            .HasMaxLength(50);

        builder.Property(p => p.ImagePath)
            .HasMaxLength(250);

        builder.Property(p => p.Gender)
            .HasColumnType("tinyint");

        // Person -> Country
        builder.HasOne(p => p.NationalityCountry)
            .WithMany(c => c.People)
            .HasForeignKey(p => p.NationalityCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Person <-> User (1:1)
        builder.HasOne(p => p.User)
            .WithOne(u => u.Person)
            .HasForeignKey<ApplicationUser>(u => u.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Person <-> Driver (1:1)
        builder.HasOne(p => p.Driver)
            .WithOne(d => d.Person)
            .HasForeignKey<Driver>(d => d.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Person -> Applications (1:M)
        builder.HasMany(p => p.Applications)
            .WithOne(a => a.ApplicantPerson)
            .HasForeignKey(a => a.ApplicantPersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

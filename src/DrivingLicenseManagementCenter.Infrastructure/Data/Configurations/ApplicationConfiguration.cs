using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<ApplicationEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationEntity> builder)
    {
        builder.HasKey(a => a.ApplicationId);

        builder.Property(a => a.ApplicationDate)
            .IsRequired();

        builder.Property(a => a.ApplicationStatus)
            .IsRequired()
            .HasColumnType("tinyint");

        builder.Property(a => a.LastStatusDate)
            .IsRequired();

        builder.Property(a => a.PaidFees)
            .HasColumnType("smallmoney");

        // Application -> ApplicationType
        builder.HasOne(a => a.ApplicationType)
            .WithMany(at => at.Applications)
            .HasForeignKey(a => a.ApplicationTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Application -> CreatedByUser
        builder.HasOne(a => a.CreatedByUser)
            .WithMany()
            .HasForeignKey(a => a.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class TestConfiguration : IEntityTypeConfiguration<Test>
{
    public void Configure(EntityTypeBuilder<Test> builder)
    {
        builder.HasKey(t => t.TestId);

        builder.Property(t => t.Notes)
            .HasMaxLength(500);

        // Test <-> TestAppointment (1:1)
        builder.HasOne(t => t.TestAppointment)
            .WithOne(ta => ta.Test)
            .HasForeignKey<Test>(t => t.TestAppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Test -> CreatedByUser
        builder.HasOne(t => t.CreatedByUser)
            .WithMany()
            .HasForeignKey(t => t.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

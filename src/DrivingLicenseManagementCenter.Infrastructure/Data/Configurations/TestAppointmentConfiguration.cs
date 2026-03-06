using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Configurations;

public class TestAppointmentConfiguration : IEntityTypeConfiguration<TestAppointment>
{
    public void Configure(EntityTypeBuilder<TestAppointment> builder)
    {
        builder.HasKey(ta => ta.TestAppointmentId);

        builder.Property(ta => ta.AppointmentDate)
            .IsRequired();

        builder.Property(ta => ta.PaidFees)
            .HasColumnType("smallmoney");

        // TestAppointment -> TestType
        builder.HasOne(ta => ta.TestType)
            .WithMany(tt => tt.TestAppointments)
            .HasForeignKey(ta => ta.TestTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // TestAppointment -> LocalDrivingLicenseApplication
        builder.HasOne(ta => ta.LocalDrivingLicenseApplication)
            .WithMany(l => l.TestAppointments)
            .HasForeignKey(ta => ta.LocalDrivingLicenseApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        // TestAppointment -> CreatedByUser
        builder.HasOne(ta => ta.CreatedByUser)
            .WithMany()
            .HasForeignKey(ta => ta.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // TestAppointment -> RetakeTestApplication (nullable)
        builder.HasOne(ta => ta.RetakeTestApplication)
            .WithMany(a => a.RetakeTestAppointments)
            .HasForeignKey(ta => ta.RetakeTestApplicationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

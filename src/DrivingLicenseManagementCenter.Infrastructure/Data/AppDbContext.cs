using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, int>(options)
{
    public DbSet<Person> People { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<Country> Countries { get; set; } = null!;
    public DbSet<Driver> Drivers { get; set; } = null!;
    public DbSet<ApplicationType> ApplicationTypes { get; set; } = null!;
    public DbSet<ApplicationEntity> Applications { get; set; } = null!;
    public DbSet<LicenseClass> LicenseClasses { get; set; } = null!;
    public DbSet<LocalDrivingLicenseApplication> LocalDrivingLicenseApplications { get; set; } = null!;
    public DbSet<TestType> TestTypes { get; set; } = null!;
    public DbSet<TestAppointment> TestAppointments { get; set; } = null!;
    public DbSet<Test> Tests { get; set; } = null!;
    public DbSet<License> Licenses { get; set; } = null!;
    public DbSet<DetainedLicense> DetainedLicenses { get; set; } = null!;
    public DbSet<InternationalLicense> InternationalLicenses { get; set; } = null!;

    // ── Views (keyless) ──────────────────────────────────────────────────────
    public DbSet<LocalDrivingLicenseApplicationView> LocalDrivingLicenseApplicationViews { get; set; } = null!;
    public DbSet<LicenseDetailsView> LicenseDetailsViews { get; set; } = null!;
    public DbSet<DriverView> DriverViews { get; set; } = null!;
    public DbSet<InternationalLicenseView> InternationalLicenseViews { get; set; } = null!;
    public DbSet<DetainedLicenseView> DetainedLicenseViews { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

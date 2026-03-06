using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class LicenseRepository(AppDbContext context)
    : GenericRepository<License>(context), ILicenseRepository
{
    public async Task<License?> GetByIdWithDetailsAsync(int id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Licenses
            .Include(l => l.Application)
                .ThenInclude(a => a.ApplicantPerson)
            .Include(l => l.Driver)
                .ThenInclude(d => d.Person)
            .Include(l => l.LicenseClass)
            .Include(l => l.CreatedByUser)
            .Include(l => l.DetainedLicenses)
            .FirstOrDefaultAsync(l => l.LicenseId == id, cancellationToken);
    }

    public async Task<License?> GetByApplicationIdWithDetailsAsync(int applicationId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Licenses
            .Include(l => l.Driver)
                .ThenInclude(d => d.Person)
            .Include(l => l.LicenseClass)
            .Include(l => l.DetainedLicenses)
            .FirstOrDefaultAsync(l => l.ApplicationId == applicationId, cancellationToken);
    }

    public async Task<IEnumerable<License>> GetByDriverIdAsync(int driverId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Licenses
            .Include(l => l.LicenseClass)
            .Include(l => l.DetainedLicenses)
            .Where(l => l.DriverId == driverId)
            .OrderByDescending(l => l.IssueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<License?> GetActiveByDriverAndClassAsync(int driverId, int licenseClassId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Licenses
            .FirstOrDefaultAsync(l => l.DriverId == driverId
                                   && l.LicenseClassId == licenseClassId
                                   && l.IsActive,
                cancellationToken);
    }

    // ── View-based queries ────────────────────────────────────────────────

    public async Task<LicenseDetailsView?> GetViewByIdAsync(int licenseId,
        CancellationToken cancellationToken = default)
    {
        return await Context.LicenseDetailsViews
            .FirstOrDefaultAsync(v => v.LicenseId == licenseId, cancellationToken);
    }

    public async Task<LicenseDetailsView?> GetViewByApplicationIdAsync(int applicationId,
        CancellationToken cancellationToken = default)
    {
        return await Context.LicenseDetailsViews
            .FirstOrDefaultAsync(v => v.ApplicationId == applicationId, cancellationToken);
    }

    public async Task<IEnumerable<LicenseDetailsView>> GetViewsByPersonIdAsync(int personId,
        CancellationToken cancellationToken = default)
    {
        return await Context.LicenseDetailsViews
            .Where(v => v.PersonId == personId)
            .OrderByDescending(v => v.IssueDate)
            .ToListAsync(cancellationToken);
    }
}

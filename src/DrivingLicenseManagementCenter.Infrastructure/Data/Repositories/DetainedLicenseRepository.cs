using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class DetainedLicenseRepository(AppDbContext context)
    : GenericRepository<DetainedLicense>(context), IDetainedLicenseRepository
{
    public async Task<DetainedLicense?> GetByIdWithDetailsAsync(int id,
        CancellationToken cancellationToken = default)
    {
        return await Context.DetainedLicenses
            .Include(dl => dl.License)
                .ThenInclude(l => l.Driver)
                    .ThenInclude(d => d.Person)
            .Include(dl => dl.License)
                .ThenInclude(l => l.LicenseClass)
            .Include(dl => dl.CreatedByUser)
            .Include(dl => dl.ReleasedByUser)
            .Include(dl => dl.ReleaseApplication)
            .FirstOrDefaultAsync(dl => dl.DetainId == id, cancellationToken);
    }

    public async Task<DetainedLicense?> GetActiveByLicenseIdAsync(int licenseId,
        CancellationToken cancellationToken = default)
    {
        return await Context.DetainedLicenses
            .FirstOrDefaultAsync(dl => dl.LicenseId == licenseId && !dl.IsReleased, cancellationToken);
    }

    public async Task<IEnumerable<DetainedLicense>> GetByLicenseIdAsync(int licenseId,
        CancellationToken cancellationToken = default)
    {
        return await Context.DetainedLicenses
            .Where(dl => dl.LicenseId == licenseId)
            .OrderByDescending(dl => dl.DetainDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DetainedLicenseView>> GetAllViewAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.DetainedLicenseViews
            .OrderByDescending(v => v.DetainDate)
            .ToListAsync(cancellationToken);
    }
}

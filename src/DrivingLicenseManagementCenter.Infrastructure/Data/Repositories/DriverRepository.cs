using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class DriverRepository(AppDbContext context)
    : GenericRepository<Driver>(context), IDriverRepository
{
    public async Task<Driver?> GetByPersonIdAsync(int personId, CancellationToken cancellationToken = default)
    {
        return await Context.Drivers
            .FirstOrDefaultAsync(d => d.PersonId == personId, cancellationToken);
    }

    public async Task<Driver?> GetByIdWithPersonAsync(int driverId, CancellationToken cancellationToken = default)
    {
        return await Context.Drivers
            .Include(d => d.Person)
            .FirstOrDefaultAsync(d => d.DriverId == driverId, cancellationToken);
    }

    public async Task<IEnumerable<Driver>> GetAllWithPersonAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Drivers
            .Include(d => d.Person)
            .OrderByDescending(d => d.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DriverView>> GetAllViewAsync(CancellationToken cancellationToken = default)
    {
        return await Context.DriverViews
            .OrderByDescending(v => v.CreatedDate)
            .ToListAsync(cancellationToken);
    }
}

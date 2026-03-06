using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class InternationalLicenseRepository(AppDbContext context)
    : GenericRepository<InternationalLicense>(context), IInternationalLicenseRepository
{
    public async Task<bool> HasActiveByDriverIdAsync(int driverId, CancellationToken cancellationToken = default)
    {
        return await Context.InternationalLicenses
            .AnyAsync(
                il => il.IsActive
                   && il.LocalLicense.DriverId == driverId,
                cancellationToken);
    }

    public async Task<IEnumerable<InternationalLicenseView>> GetAllViewAsync(CancellationToken cancellationToken = default)
    {
        return await Context.InternationalLicenseViews
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<InternationalLicenseView>> GetByDriverIdAsync(int driverId, CancellationToken cancellationToken = default)
    {
        return await Context.InternationalLicenseViews
            .AsNoTracking()
            .Where(v => v.DriverId == driverId)
            .OrderByDescending(v => v.IssueDate)
            .ToListAsync(cancellationToken);
    }
}

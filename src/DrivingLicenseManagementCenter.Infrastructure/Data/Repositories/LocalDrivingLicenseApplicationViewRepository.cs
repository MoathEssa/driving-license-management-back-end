using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class LocalDrivingLicenseApplicationViewRepository(AppDbContext context)
    : ILocalDrivingLicenseApplicationViewRepository
{
    public async Task<IEnumerable<LocalDrivingLicenseApplicationView>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.LocalDrivingLicenseApplicationViews
            .AsNoTracking()
            .OrderBy(v => v.ApplicationId)
            .ToListAsync(cancellationToken);
    }
}

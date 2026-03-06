using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using Microsoft.EntityFrameworkCore;
using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class ApplicationRepository(AppDbContext context)
    : GenericRepository<ApplicationEntity>(context), IApplicationRepository
{
    public async Task<ApplicationEntity?> GetByIdWithDetailsAsync(int applicationId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Applications
            .Include(a => a.ApplicantPerson)
            .Include(a => a.ApplicationType)
            .Include(a => a.CreatedByUser)
            .FirstOrDefaultAsync(a => a.ApplicationId == applicationId, cancellationToken);
    }

    public async Task<IEnumerable<ApplicationEntity>> GetByPersonIdAsync(int personId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Applications
            .Include(a => a.ApplicationType)
            .Where(a => a.ApplicantPersonId == personId)
            .OrderByDescending(a => a.ApplicationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasActiveApplicationAsync(int personId, int applicationTypeId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Applications
            .AnyAsync(a => a.ApplicantPersonId == personId
                          && a.ApplicationTypeId == applicationTypeId
                          && a.ApplicationStatus == ApplicationStatus.New,
                cancellationToken);
    }
}

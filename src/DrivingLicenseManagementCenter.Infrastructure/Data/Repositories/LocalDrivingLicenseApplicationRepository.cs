using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class LocalDrivingLicenseApplicationRepository(AppDbContext context)
    : GenericRepository<LocalDrivingLicenseApplication>(context), ILocalDrivingLicenseApplicationRepository
{
    public async Task<LocalDrivingLicenseApplication?> GetByIdWithDetailsAsync(int id,
        CancellationToken cancellationToken = default)
    {
        return await Context.LocalDrivingLicenseApplications
            .Include(l => l.Application)
                .ThenInclude(a => a.ApplicantPerson)
            .Include(l => l.Application)
                .ThenInclude(a => a.ApplicationType)
            .Include(l => l.LicenseClass)
            .FirstOrDefaultAsync(l => l.LocalDrivingLicenseApplicationId == id, cancellationToken);
    }

    public async Task<LocalDrivingLicenseApplication?> GetByApplicationIdWithDetailsAsync(int applicationId,
        CancellationToken cancellationToken = default)
    {
        return await Context.LocalDrivingLicenseApplications
            .Include(l => l.Application)
                .ThenInclude(a => a.ApplicantPerson)
            .Include(l => l.Application)
                .ThenInclude(a => a.ApplicationType)
            .Include(l => l.LicenseClass)
            .Include(l => l.TestAppointments)
                .ThenInclude(ta => ta.Test)
            .FirstOrDefaultAsync(l => l.ApplicationId == applicationId, cancellationToken);
    }

    public async Task<IEnumerable<LocalDrivingLicenseApplication>> GetAllWithDetailsAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.LocalDrivingLicenseApplications
            .Include(l => l.Application)
                .ThenInclude(a => a.ApplicantPerson)
            .Include(l => l.LicenseClass)
            .OrderByDescending(l => l.Application.ApplicationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasActiveApplicationForPersonAsync(
        int personId,
        int licenseClassId,
        CancellationToken cancellationToken = default)
    {
        return await Context.LocalDrivingLicenseApplications
            .AnyAsync(
                ldla => ldla.LicenseClassId == licenseClassId
                     && ldla.Application.ApplicantPersonId == personId
                     && (ldla.Application.ApplicationStatus == ApplicationStatus.New
                      || ldla.Application.ApplicationStatus == ApplicationStatus.Completed),
                cancellationToken);
    }
}

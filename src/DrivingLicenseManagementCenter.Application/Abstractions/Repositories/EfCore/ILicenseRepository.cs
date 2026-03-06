using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface ILicenseRepository : IGenericRepository<License>
{
    Task<License?> GetByIdWithDetailsAsync(int licenseId, CancellationToken cancellationToken = default);
    Task<License?> GetByApplicationIdWithDetailsAsync(int applicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<License>> GetByDriverIdAsync(int driverId, CancellationToken cancellationToken = default);
    Task<License?> GetActiveByDriverAndClassAsync(int driverId, int licenseClassId, CancellationToken cancellationToken = default);

    // View-based queries (no EF includes)
    Task<LicenseDetailsView?> GetViewByIdAsync(int licenseId, CancellationToken cancellationToken = default);
    Task<LicenseDetailsView?> GetViewByApplicationIdAsync(int applicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<LicenseDetailsView>> GetViewsByPersonIdAsync(int personId, CancellationToken cancellationToken = default);
}

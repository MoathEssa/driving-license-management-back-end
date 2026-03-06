using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface IDetainedLicenseRepository : IGenericRepository<DetainedLicense>
{
    Task<DetainedLicense?> GetByIdWithDetailsAsync(int detainId, CancellationToken cancellationToken = default);
    Task<DetainedLicense?> GetActiveByLicenseIdAsync(int licenseId, CancellationToken cancellationToken = default);
    Task<IEnumerable<DetainedLicense>> GetByLicenseIdAsync(int licenseId, CancellationToken cancellationToken = default);

    // View-based queries
    Task<IEnumerable<DetainedLicenseView>> GetAllViewAsync(CancellationToken cancellationToken = default);
}

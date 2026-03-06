using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface IInternationalLicenseRepository : IGenericRepository<InternationalLicense>
{
    Task<bool> HasActiveByDriverIdAsync(int driverId, CancellationToken cancellationToken = default);
    Task<IEnumerable<InternationalLicenseView>> GetAllViewAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<InternationalLicenseView>> GetByDriverIdAsync(int driverId, CancellationToken cancellationToken = default);
}

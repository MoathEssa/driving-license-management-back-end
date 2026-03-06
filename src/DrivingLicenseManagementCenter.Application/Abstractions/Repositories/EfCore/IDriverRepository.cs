using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface IDriverRepository : IGenericRepository<Driver>
{
    Task<Driver?> GetByPersonIdAsync(int personId, CancellationToken cancellationToken = default);
    Task<Driver?> GetByIdWithPersonAsync(int driverId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Driver>> GetAllWithPersonAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<DriverView>> GetAllViewAsync(CancellationToken cancellationToken = default);
}

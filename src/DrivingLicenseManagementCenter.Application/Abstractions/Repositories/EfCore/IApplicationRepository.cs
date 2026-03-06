using ApplicationEntity = DrivingLicenseManagementCenter.Domain.Entities.Application;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface IApplicationRepository : IGenericRepository<ApplicationEntity>
{
    Task<ApplicationEntity?> GetByIdWithDetailsAsync(int applicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ApplicationEntity>> GetByPersonIdAsync(int personId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveApplicationAsync(int personId, int applicationTypeId, CancellationToken cancellationToken = default);
}

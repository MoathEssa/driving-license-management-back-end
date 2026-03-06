using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;

public interface IPersonRepository : IGenericRepository<Person>
{
    Task<Person?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default);
    Task<Person?> GetWithUserAsync(int personId, CancellationToken cancellationToken = default);
    Task<Person?> GetWithUserAsync(string nationalNo, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default);
}

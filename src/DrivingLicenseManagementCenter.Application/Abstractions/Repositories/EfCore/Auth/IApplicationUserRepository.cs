using DrivingLicenseManagementCenter.Domain.Entities.Auth;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;

public interface IApplicationUserRepository : IGenericRepository<ApplicationUser>
{
    Task<ApplicationUser?> GetByEmailWithPersonAsync(string email, CancellationToken cancellationToken = default);
    Task<ApplicationUser?> GetByIdWithPersonAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Single query that fetches all users with their Person data and all assigned role names.
    /// </summary>
    Task<IEnumerable<(ApplicationUser User, IList<string> Roles)>> GetAllWithRolesAsync(
        CancellationToken cancellationToken = default);
}

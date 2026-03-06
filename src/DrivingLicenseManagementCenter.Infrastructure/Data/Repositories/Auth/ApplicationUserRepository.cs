using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories.Auth;

public class ApplicationUserRepository(AppDbContext context)
    : GenericRepository<ApplicationUser>(context), IApplicationUserRepository
{
    public async Task<ApplicationUser?> GetByEmailWithPersonAsync(string email,
        CancellationToken cancellationToken = default)
    {
        return await Context.Users
            .Include(u => u.Person)
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<ApplicationUser?> GetByIdWithPersonAsync(int userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Users
            .Include(u => u.Person)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }

    public async Task<IEnumerable<(ApplicationUser User, IList<string> Roles)>> GetAllWithRolesAsync(
        CancellationToken cancellationToken = default)
    {
        // Single query: users + persons, then batch-join role names in one extra query via EF projection
        var rows = await Context.Users
            .Include(u => u.Person)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new
            {
                User = u,
                Roles = Context.UserRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Join(Context.Roles,
                        ur => ur.RoleId,
                        r => r.Id,
                        (ur, r) => r.Name!)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return rows.Select(r => (r.User, (IList<string>)r.Roles));
    }
}

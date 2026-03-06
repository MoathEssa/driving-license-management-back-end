using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories.Auth;

public class PersonRepository(AppDbContext context)
    : GenericRepository<Person>(context), IPersonRepository
{
    public async Task<Person?> GetByNationalNoAsync(string nationalNo,
        CancellationToken cancellationToken = default)
    {
        return await Context.People
            .FirstOrDefaultAsync(p => p.NationalNo == nationalNo, cancellationToken);
    }

    public async Task<Person?> GetWithUserAsync(int personId,
        CancellationToken cancellationToken = default)
    {
        return await Context.People
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.PersonId == personId, cancellationToken);
    }

    public async Task<Person?> GetWithUserAsync(string nationalNo,
        CancellationToken cancellationToken = default)
    {
        return await Context.People
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.NationalNo == nationalNo, cancellationToken);
    }

    public async Task<bool> ExistsByNationalNoAsync(string nationalNo,
        CancellationToken cancellationToken = default)
    {
        return await Context.People
            .AnyAsync(p => p.NationalNo == nationalNo, cancellationToken);
    }
}

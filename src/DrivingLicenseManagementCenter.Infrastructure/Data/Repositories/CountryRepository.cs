using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class CountryRepository(AppDbContext context)
    : GenericRepository<Country>(context), ICountryRepository
{
    public async Task<Country?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await Context.Countries
            .FirstOrDefaultAsync(c => c.CountryName == name, cancellationToken);
    }
}

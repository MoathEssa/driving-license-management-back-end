using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class TestRepository(AppDbContext context)
    : GenericRepository<Test>(context), ITestRepository
{
    public async Task<Test?> GetByAppointmentIdAsync(int testAppointmentId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Tests
            .Include(t => t.TestAppointment)
                .ThenInclude(ta => ta.TestType)
            .Include(t => t.CreatedByUser)
            .FirstOrDefaultAsync(t => t.TestAppointmentId == testAppointmentId, cancellationToken);
    }
}

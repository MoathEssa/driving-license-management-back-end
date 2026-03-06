using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class TestAppointmentRepository(AppDbContext context)
    : GenericRepository<TestAppointment>(context), ITestAppointmentRepository
{
    public async Task<TestAppointment?> GetByIdWithDetailsAsync(int id,
        CancellationToken cancellationToken = default)
    {
        return await Context.TestAppointments
            .Include(ta => ta.TestType)
            .Include(ta => ta.LocalDrivingLicenseApplication)
                .ThenInclude(l => l.Application)
                    .ThenInclude(a => a.ApplicantPerson)
            .Include(ta => ta.CreatedByUser)
            .Include(ta => ta.Test)
            .FirstOrDefaultAsync(ta => ta.TestAppointmentId == id, cancellationToken);
    }

    public async Task<IEnumerable<TestAppointment>> GetByLocalApplicationIdAsync(int localApplicationId,
        CancellationToken cancellationToken = default)
    {
        return await Context.TestAppointments
            .Include(ta => ta.TestType)
            .Include(ta => ta.Test)
            .Where(ta => ta.LocalDrivingLicenseApplicationId == localApplicationId)
            .OrderByDescending(ta => ta.AppointmentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasActiveAppointmentAsync(int localApplicationId, int testTypeId,
        CancellationToken cancellationToken = default)
    {
        return await Context.TestAppointments
            .AnyAsync(ta => ta.LocalDrivingLicenseApplicationId == localApplicationId
                         && ta.TestTypeId == testTypeId
                         && !ta.IsLocked,
                cancellationToken);
    }

    public async Task<IEnumerable<TestAppointment>> GetByLocalApplicationIdAndTypeAsync(
        int localApplicationId, int testTypeId, CancellationToken cancellationToken = default)
    {
        return await Context.TestAppointments
            .Include(ta => ta.TestType)
            .Include(ta => ta.Test)
            .Where(ta => ta.LocalDrivingLicenseApplicationId == localApplicationId
                      && ta.TestTypeId == testTypeId)
            .OrderByDescending(ta => ta.AppointmentDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasPassedTestAsync(int localApplicationId, int testTypeId,
        CancellationToken cancellationToken = default)
    {
        return await Context.TestAppointments
            .AnyAsync(ta => ta.LocalDrivingLicenseApplicationId == localApplicationId
                         && ta.TestTypeId == testTypeId
                         && ta.Test != null
                         && ta.Test.TestResult,
                cancellationToken);
    }
}

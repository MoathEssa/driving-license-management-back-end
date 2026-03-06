using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface ITestRepository : IGenericRepository<Test>
{
    Task<Test?> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default);
}

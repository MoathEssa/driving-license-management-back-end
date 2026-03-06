using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface ITestAppointmentRepository : IGenericRepository<TestAppointment>
{
    Task<TestAppointment?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TestAppointment>> GetByLocalApplicationIdAsync(int localApplicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TestAppointment>> GetByLocalApplicationIdAndTypeAsync(int localApplicationId, int testTypeId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveAppointmentAsync(int localApplicationId, int testTypeId, CancellationToken cancellationToken = default);
    Task<bool> HasPassedTestAsync(int localApplicationId, int testTypeId, CancellationToken cancellationToken = default);
}

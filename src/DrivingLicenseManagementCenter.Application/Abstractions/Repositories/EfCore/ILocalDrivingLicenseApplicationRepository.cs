using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface ILocalDrivingLicenseApplicationRepository : IGenericRepository<LocalDrivingLicenseApplication>
{
    Task<LocalDrivingLicenseApplication?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<LocalDrivingLicenseApplication?> GetByApplicationIdWithDetailsAsync(int applicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<LocalDrivingLicenseApplication>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns true if the person already has a LocalDrivingLicenseApplication
    /// for the given license class with status New or Completed.
    /// </summary>
    Task<bool> HasActiveApplicationForPersonAsync(
        int personId,
        int licenseClassId,
        CancellationToken cancellationToken = default);
}

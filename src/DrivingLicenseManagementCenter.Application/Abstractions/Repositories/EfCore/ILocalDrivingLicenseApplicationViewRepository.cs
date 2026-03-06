using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

/// <summary>
/// Read-only repository for the vw_LocalDrivingLicenseApplicationsWithPassedTests view.
/// </summary>
public interface ILocalDrivingLicenseApplicationViewRepository
{
    Task<IEnumerable<LocalDrivingLicenseApplicationView>> GetAllAsync(
        CancellationToken cancellationToken = default);
}

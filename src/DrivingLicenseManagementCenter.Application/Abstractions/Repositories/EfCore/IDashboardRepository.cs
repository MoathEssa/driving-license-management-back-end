using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Dashboard;

namespace DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;

public interface IDashboardRepository
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}

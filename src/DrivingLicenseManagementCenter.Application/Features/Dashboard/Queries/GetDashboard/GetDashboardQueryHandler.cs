using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Dashboard;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Dashboard.Queries.GetDashboard;

public class GetDashboardQueryHandler(IDashboardRepository dashboardRepository)
    : IRequestHandler<GetDashboardQuery, Result<DashboardDto>>
{
    public async Task<Result<DashboardDto>> Handle(
        GetDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var dashboard = await dashboardRepository.GetDashboardAsync(cancellationToken);
        return Result<DashboardDto>.Success(dashboard);
    }
}

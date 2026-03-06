using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Dashboard;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Dashboard.Queries.GetDashboard;

public record GetDashboardQuery : IRequest<Result<DashboardDto>>;

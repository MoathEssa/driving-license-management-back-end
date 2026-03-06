using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestAppointments.Queries.GetTestAppointmentsByType;

public class GetTestAppointmentsByTypeQueryHandler(
    ITestAppointmentRepository testAppointmentRepository)
    : IRequestHandler<GetTestAppointmentsByTypeQuery, Result<IEnumerable<TestAppointmentDto>>>
{
    public async Task<Result<IEnumerable<TestAppointmentDto>>> Handle(
        GetTestAppointmentsByTypeQuery request,
        CancellationToken cancellationToken)
    {
        var appointments = await testAppointmentRepository
            .GetByLocalApplicationIdAndTypeAsync(
                request.LocalDrivingLicenseApplicationId,
                request.TestTypeId,
                cancellationToken);

        var dtos = appointments.Select(ta => new TestAppointmentDto(
            ta.TestAppointmentId,
            ta.AppointmentDate,
            ta.PaidFees,
            ta.IsLocked,
            ta.RetakeTestApplicationId,
            ta.Test?.TestResult,
            ta.Test?.Notes));

        return Result<IEnumerable<TestAppointmentDto>>.Success(dtos);
    }
}

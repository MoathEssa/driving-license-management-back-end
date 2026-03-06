using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Applications;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Applications.LocalDrivingLicenseApplications.Queries.GetLocalDrivingLicenseApplicationDetails;

public class GetLocalDrivingLicenseApplicationDetailsQueryHandler(
    ILocalDrivingLicenseApplicationRepository ldlaRepository,
    ITestAppointmentRepository testAppointmentRepository)
    : IRequestHandler<GetLocalDrivingLicenseApplicationDetailsQuery,
        Result<LocalDrivingLicenseApplicationDetailsDto>>
{
    public async Task<Result<LocalDrivingLicenseApplicationDetailsDto>> Handle(
        GetLocalDrivingLicenseApplicationDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var ldla = await ldlaRepository.GetByApplicationIdWithDetailsAsync(
            request.ApplicationId, cancellationToken);

        if (ldla is null)
            return Result<LocalDrivingLicenseApplicationDetailsDto>
                .NotFound("LocalDrivingLicenseApplication", request.ApplicationId);

        // Count passed tests (Vision=1, Written=2, Practical=3)
        int passedTests = 0;
        foreach (var typeId in new[] { TestTypeConstants.Vision, TestTypeConstants.Written, TestTypeConstants.Practical })
        {
            if (await testAppointmentRepository.HasPassedTestAsync(
                    ldla.LocalDrivingLicenseApplicationId, typeId, cancellationToken))
                passedTests++;
        }

        var person = ldla.Application.ApplicantPerson;
        var fullName = string.Join(" ",
            new[] { person.FirstName, person.SecondName, person.ThirdName, person.LastName }
                .Where(n => !string.IsNullOrWhiteSpace(n)));

        return Result<LocalDrivingLicenseApplicationDetailsDto>.Success(
            new LocalDrivingLicenseApplicationDetailsDto(
                ldla.LocalDrivingLicenseApplicationId,
                ldla.ApplicationId,
                ldla.LicenseClass.ClassName,
                fullName,
                (int)ldla.Application.ApplicationStatus,
                passedTests));
    }
}

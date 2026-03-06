using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestTypes.Commands.UpdateTestType;

public class UpdateTestTypeCommandHandler(
    ITestTypeRepository testTypeRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTestTypeCommand, Result<TestTypeDto>>
{
    public async Task<Result<TestTypeDto>> Handle(
        UpdateTestTypeCommand request,
        CancellationToken cancellationToken)
    {
        var testType = await testTypeRepository.GetByIdAsync(
            request.TestTypeId, cancellationToken);

        if (testType is null)
            return Result<TestTypeDto>.NotFound("TestType", request.TestTypeId);

        testType.TestTypeTitle = request.TestTypeTitle;
        testType.TestTypeDescription = request.TestTypeDescription;
        testType.TestTypeFees = request.TestTypeFees;

        testTypeRepository.Update(testType);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TestTypeDto>.Success(new TestTypeDto(
            testType.TestTypeId,
            testType.TestTypeTitle,
            testType.TestTypeDescription,
            testType.TestTypeFees));
    }
}

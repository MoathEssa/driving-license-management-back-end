using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Tests;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Tests.TestTypes.Queries.GetAllTestTypes;

public class GetAllTestTypesQueryHandler(ITestTypeRepository testTypeRepository)
    : IRequestHandler<GetAllTestTypesQuery, Result<IEnumerable<TestTypeDto>>>
{
    public async Task<Result<IEnumerable<TestTypeDto>>> Handle(
        GetAllTestTypesQuery request,
        CancellationToken cancellationToken)
    {
        var types = await testTypeRepository.FindAllAsync(
            orderBy: q => q.OrderBy(t => t.TestTypeId),
            cancellationToken: cancellationToken);

        var dtos = types.Select(t => new TestTypeDto(
            t.TestTypeId,
            t.TestTypeTitle,
            t.TestTypeDescription,
            t.TestTypeFees));

        return Result<IEnumerable<TestTypeDto>>.Success(dtos);
    }
}

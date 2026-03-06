using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class TestTypeRepository(AppDbContext context)
    : GenericRepository<TestType>(context), ITestTypeRepository
{
}

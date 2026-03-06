using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class ApplicationTypeRepository(AppDbContext context)
    : GenericRepository<ApplicationType>(context), IApplicationTypeRepository;

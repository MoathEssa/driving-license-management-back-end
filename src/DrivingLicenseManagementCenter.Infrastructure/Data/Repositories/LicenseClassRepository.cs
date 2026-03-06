using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class LicenseClassRepository(AppDbContext context)
    : GenericRepository<LicenseClass>(context), ILicenseClassRepository;

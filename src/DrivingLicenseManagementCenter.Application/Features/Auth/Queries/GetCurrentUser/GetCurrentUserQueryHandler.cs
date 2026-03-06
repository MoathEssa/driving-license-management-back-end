using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.Errors;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DrivingLicenseManagementCenter.Application.Features.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler(
    ICurrentUserService currentUserService,
    IApplicationUserRepository userRepository,
    UserManager<ApplicationUser> userManager)
    : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserResponse>>
{
    public async Task<Result<CurrentUserResponse>> Handle(GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
            return Result<CurrentUserResponse>.Unauthorized("User is not authenticated.");

        var user = await userRepository.GetByIdWithPersonAsync(
            currentUserService.UserId.Value, cancellationToken);

        if (user is null)
            return Result<CurrentUserResponse>.NotFound("User", currentUserService.UserId.Value);

        var roles = await userManager.GetRolesAsync(user);
        var person = user.Person;
        var fullName = $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}".Trim();

        var response = new CurrentUserResponse(
            user.Id,
            user.Email!,
            fullName,
            roles,
            user.IsActive,
            user.CreatedAt,
            user.LastLoginAt);

        return Result<CurrentUserResponse>.Success(response);
    }
}

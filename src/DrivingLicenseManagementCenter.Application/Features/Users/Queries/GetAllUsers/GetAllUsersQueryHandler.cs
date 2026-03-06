using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Users;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersQueryHandler(IApplicationUserRepository userRepository)
    : IRequestHandler<GetAllUsersQuery, Result<IEnumerable<UserDto>>>
{
    public async Task<Result<IEnumerable<UserDto>>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        var usersWithRoles = await userRepository.GetAllWithRolesAsync(cancellationToken);

        var dtos = usersWithRoles.Select(entry =>
        {
            var (u, roles) = entry;
            var person = u.Person;

            var fullName = person != null
                ? $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}"
                    .Replace("  ", " ").Trim()
                : string.Empty;

            var rolesString = roles.Count > 0
                ? string.Join(", ", roles)
                : "User";

            return new UserDto(
                UserId: u.Id,
                PersonId: u.PersonId,
                Email: u.Email ?? string.Empty,
                Role: rolesString,
                FullName: fullName,
                PhoneNumber: person?.Phone,
                IsActive: u.IsActive,
                CreatedAt: u.CreatedAt,
                UpdatedAt: null);
        });

        return Result<IEnumerable<UserDto>>.Success(dtos);
    }
}

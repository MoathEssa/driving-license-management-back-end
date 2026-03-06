using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Queries.GetAllPersons;

public class GetAllPersonsQueryHandler(IPersonRepository personRepository)
    : IRequestHandler<GetAllPersonsQuery, Result<IEnumerable<PersonDto>>>
{
    public async Task<Result<IEnumerable<PersonDto>>> Handle(
        GetAllPersonsQuery request,
        CancellationToken cancellationToken)
    {
        var people = await personRepository.FindAllAsync(
            orderBy: q => q.OrderBy(p => p.LastName).ThenBy(p => p.FirstName),
            cancellationToken: cancellationToken);

        var dtos = people.Select(p => new PersonDto(
            p.PersonId,
            p.NationalNo,
            p.FirstName,
            p.SecondName,
            p.ThirdName,
            p.LastName,
            $"{p.FirstName} {p.SecondName} {p.ThirdName} {p.LastName}".Replace("  ", " ").Trim(),
            p.DateOfBirth,
            p.Gender.HasValue ? (int)p.Gender.Value : null,
            p.Email,
            p.Phone,
            p.Address,
            p.NationalityCountryId,
            p.ImagePath));

        return Result<IEnumerable<PersonDto>>.Success(dtos);
    }
}

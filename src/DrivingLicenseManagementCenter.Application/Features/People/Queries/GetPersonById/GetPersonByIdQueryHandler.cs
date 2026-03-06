using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Queries.GetPersonById;

public class GetPersonByIdQueryHandler(IPersonRepository personRepository)
    : IRequestHandler<GetPersonByIdQuery, Result<PersonDto>>
{
    public async Task<Result<PersonDto>> Handle(
        GetPersonByIdQuery request,
        CancellationToken cancellationToken)
    {
        var person = await personRepository.GetByIdAsync(request.PersonId, cancellationToken);

        if (person is null)
            return Result<PersonDto>.NotFound("Person", request.PersonId);

        var dto = new PersonDto(
            person.PersonId,
            person.NationalNo,
            person.FirstName,
            person.SecondName,
            person.ThirdName,
            person.LastName,
            $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}".Replace("  ", " ").Trim(),
            person.DateOfBirth,
            person.Gender.HasValue ? (int)person.Gender.Value : null,
            person.Email,
            person.Phone,
            person.Address,
            person.NationalityCountryId,
            person.ImagePath);

        return Result<PersonDto>.Success(dto);
    }
}

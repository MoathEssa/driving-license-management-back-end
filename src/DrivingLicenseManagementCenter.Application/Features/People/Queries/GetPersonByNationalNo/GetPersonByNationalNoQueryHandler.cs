using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Queries.GetPersonByNationalNo;

public class GetPersonByNationalNoQueryHandler(IPersonRepository personRepository)
    : IRequestHandler<GetPersonByNationalNoQuery, Result<PersonWithUserStatusDto>>
{
    public async Task<Result<PersonWithUserStatusDto>> Handle(
        GetPersonByNationalNoQuery request,
        CancellationToken cancellationToken)
    {
        var person = await personRepository.GetWithUserAsync(
            request.NationalNo, cancellationToken);

        if (person is null)
            return Result<PersonWithUserStatusDto>.NotFound(
                "Person", $"NationalNo: {request.NationalNo}");

        var fullName = $"{person.FirstName} {person.SecondName} {person.ThirdName} {person.LastName}"
            .Replace("  ", " ").Trim();

        var dto = new PersonWithUserStatusDto(
            person.PersonId,
            person.NationalNo,
            person.FirstName,
            person.SecondName,
            person.ThirdName,
            person.LastName,
            fullName,
            person.DateOfBirth,
            person.Gender.HasValue ? (int)person.Gender.Value : null,
            person.Email,
            person.Phone,
            person.Address,
            person.NationalityCountryId,
            person.ImagePath,
            person.User is not null,
            person.User?.Id);

        return Result<PersonWithUserStatusDto>.Success(dto);
    }
}

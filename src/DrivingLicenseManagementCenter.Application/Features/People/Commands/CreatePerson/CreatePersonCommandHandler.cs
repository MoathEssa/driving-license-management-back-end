using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Commands.CreatePerson;

public class CreatePersonCommandHandler(
    IPersonRepository personRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<CreatePersonCommand, Result<PersonDto>>
{
    public async Task<Result<PersonDto>> Handle(
        CreatePersonCommand request,
        CancellationToken cancellationToken)
    {
        if (await personRepository.ExistsByNationalNoAsync(request.NationalNo, cancellationToken))
            return Result<PersonDto>.Duplicate("NationalNo", "A person with this national number already exists.");

        var person = new Person
        {
            NationalNo = request.NationalNo,
            FirstName = request.FirstName,
            SecondName = request.SecondName,
            ThirdName = request.ThirdName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            NationalityCountryId = request.NationalityCountryId,
        };

        await personRepository.AddAsync(person, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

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

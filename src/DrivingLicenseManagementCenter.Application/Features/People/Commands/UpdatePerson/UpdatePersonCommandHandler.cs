using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Commands.UpdatePerson;

public class UpdatePersonCommandHandler(
    IPersonRepository personRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePersonCommand, Result<PersonDto>>
{
    public async Task<Result<PersonDto>> Handle(
        UpdatePersonCommand request,
        CancellationToken cancellationToken)
    {
        var person = await personRepository.GetByIdAsync(request.PersonId, cancellationToken);

        if (person is null)
            return Result<PersonDto>.NotFound("Person", request.PersonId);

        // Check NationalNo uniqueness if it changed
        if (person.NationalNo != request.NationalNo)
        {
            var existing = await personRepository.GetByNationalNoAsync(request.NationalNo, cancellationToken);
            if (existing is not null && existing.PersonId != request.PersonId)
                return Result<PersonDto>.Duplicate("NationalNo", "A person with this national number already exists.");
        }

        person.NationalNo = request.NationalNo;
        person.FirstName = request.FirstName;
        person.SecondName = request.SecondName;
        person.ThirdName = request.ThirdName;
        person.LastName = request.LastName;
        person.DateOfBirth = request.DateOfBirth;
        person.Gender = request.Gender;
        person.Email = request.Email;
        person.Phone = request.Phone;
        person.Address = request.Address;
        person.NationalityCountryId = request.NationalityCountryId;

        personRepository.Update(person);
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

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.People;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Commands.UpdatePerson;

public record UpdatePersonCommand(
    int PersonId,
    string NationalNo,
    string FirstName,
    string? SecondName,
    string? ThirdName,
    string LastName,
    DateOnly? DateOfBirth,
    Gender? Gender,
    string? Email,
    string? Phone,
    string? Address,
    int? NationalityCountryId) : IRequest<Result<PersonDto>>;

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string NationalNo,
    string FirstName,
    string SecondName,
    string ThirdName,
    string LastName,
    DateTime DateOfBirth,
    Gender Gender,
    string Email,
    string Password,
    string ConfirmPassword) : IRequest<Result<AuthResultInternal>>;

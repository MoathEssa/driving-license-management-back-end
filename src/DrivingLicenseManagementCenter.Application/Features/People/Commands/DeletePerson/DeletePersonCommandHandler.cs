using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Commands.DeletePerson;

public class DeletePersonCommandHandler(
    IPersonRepository personRepository,
    IEfUnitOfWork unitOfWork)
    : IRequestHandler<DeletePersonCommand, Result>
{
    public async Task<Result> Handle(
        DeletePersonCommand request,
        CancellationToken cancellationToken)
    {
        var person = await personRepository.GetWithUserAsync(request.PersonId, cancellationToken);

        if (person is null)
            return Result.NotFound("Person", request.PersonId);

        personRepository.Delete(person);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

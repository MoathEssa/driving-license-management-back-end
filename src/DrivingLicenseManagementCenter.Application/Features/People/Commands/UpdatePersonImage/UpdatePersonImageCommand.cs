using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore.Auth;
using DrivingLicenseManagementCenter.Application.Abstractions.Services;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.People.Commands.UpdatePersonImage;


public record UpdatePersonImageCommand(
    int PersonId,
    Stream ImageContent,
    string ContentType,
    string FileName) : IRequest<Result<string>>; // returns new image URL

public class UpdatePersonImageCommandHandler(
    IPersonRepository personRepository,
    IEfUnitOfWork unitOfWork,
    IAzureBlobService blobService)
    : IRequestHandler<UpdatePersonImageCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        UpdatePersonImageCommand request,
        CancellationToken cancellationToken)
    {
        var person = await personRepository.GetByIdAsync(request.PersonId, cancellationToken);
        if (person is null)
            return Result<string>.NotFound("Person", request.PersonId);

        var oldImageUrl = person.ImagePath;

        // Build a unique blob name: people/{personId}_{guid}.{ext}
        var ext = Path.GetExtension(request.FileName).ToLowerInvariant();
        var blobName = $"people/{request.PersonId}_{Guid.NewGuid():N}{ext}";

        // Upload new blob first — never leave the person without an image on failure
        var newImageUrl = await blobService.UploadAsync(
            request.ImageContent, blobName, request.ContentType, cancellationToken);

        // Persist the new URL
        person.ImagePath = newImageUrl;
        personRepository.Update(person);

        var saved = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (saved == 0)
        {
            // DB did not update — roll back the upload to keep storage consistent
            await blobService.DeleteAsync(newImageUrl, cancellationToken);
            return Result<string>.Failure(
                DrivingLicenseManagementCenter.Application.Common.Errors.Error.InvalidOperation(
                    "Failed to save image path to the database."));
        }

        // Delete old blob only after the DB is safely updated
        if (!string.IsNullOrWhiteSpace(oldImageUrl))
            await blobService.DeleteAsync(oldImageUrl, cancellationToken);

        return Result<string>.Success(newImageUrl);
    }
}

using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Abstractions.Identity;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Commands.DetainLicense;

public class DetainLicenseCommandHandler(
    ILicenseRepository licenseRepository,
    IDetainedLicenseRepository detainedLicenseRepository,
    IEfUnitOfWork unitOfWork,
    ICurrentUserService currentUserService)
    : IRequestHandler<DetainLicenseCommand, Result<DetainLicenseResponse>>
{
    public async Task<Result<DetainLicenseResponse>> Handle(
        DetainLicenseCommand request,
        CancellationToken cancellationToken)
    {
        int userId = currentUserService.UserId!.Value;

        // ── 1. Load license with details ──────────────────────────────────
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LicenseId, cancellationToken);

        if (license is null)
            return Result<DetainLicenseResponse>.NotFound("License", request.LicenseId);

        // ── 2. Must be active ─────────────────────────────────────────────
        if (!license.IsActive)
            return Result<DetainLicenseResponse>
                .BusinessRuleViolation("LICENSE_NOT_ACTIVE",
                    "License is not active.");

        // ── 3. Must not already be detained ───────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<DetainLicenseResponse>
                .BusinessRuleViolation("LICENSE_ALREADY_DETAINED",
                    "License is already detained.");

        // ── 4. Validate fine fees ─────────────────────────────────────────
        if (request.FineFees <= 0)
            return Result<DetainLicenseResponse>
                .BusinessRuleViolation("INVALID_FINE_FEES",
                    "Fine fees must be greater than zero.");

        var now = DateTime.UtcNow;

        // ── 5. Begin transaction ──────────────────────────────────────────
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        // ── 6. Create detain record ───────────────────────────────────────
        var detain = new DetainedLicense
        {
            LicenseId = license.LicenseId,
            CreatedByUserId = userId,
            DetainDate = now,
            FineFees = request.FineFees,
            IsReleased = false,
        };

        await detainedLicenseRepository.AddAsync(detain, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await unitOfWork.CommitTransactionAsync(cancellationToken);

        return Result<DetainLicenseResponse>.Success(
            new DetainLicenseResponse(
                detain.DetainId,
                detain.LicenseId,
                detain.DetainDate,
                detain.FineFees),
            "License detained successfully.");
    }
}

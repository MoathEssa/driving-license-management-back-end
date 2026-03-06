using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.DetainedLicenses;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.DetainedLicenses.Queries.GetLicenseForDetain;

public class GetLicenseForDetainQueryHandler(
    ILicenseRepository licenseRepository)
    : IRequestHandler<GetLicenseForDetainQuery, Result<DetainLicensePreviewDto>>
{
    public async Task<Result<DetainLicensePreviewDto>> Handle(
        GetLicenseForDetainQuery request,
        CancellationToken cancellationToken)
    {
        // ── 1. Load license with navigation props ─────────────────────────
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LicenseId, cancellationToken);

        if (license is null)
            return Result<DetainLicensePreviewDto>.NotFound("License", request.LicenseId);

        // ── 2. Must be active ─────────────────────────────────────────────
        if (!license.IsActive)
            return Result<DetainLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_NOT_ACTIVE",
                    "License is not active.");

        // ── 3. Must not already be detained ───────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<DetainLicensePreviewDto>
                .BusinessRuleViolation("LICENSE_ALREADY_DETAINED",
                    "License is already detained.");

        // ── 4. Load view for full flat data ───────────────────────────────
        var v = await licenseRepository.GetViewByIdAsync(request.LicenseId, cancellationToken);

        if (v is null)
            return Result<DetainLicensePreviewDto>.NotFound("License", request.LicenseId);

        return Result<DetainLicensePreviewDto>.Success(new DetainLicensePreviewDto(
            v.LicenseId,
            v.IsActive,
            v.IssueDate,
            v.ExpirationDate,
            v.LicensePaidFees,
            v.LicenseNotes,
            v.DriverId,
            v.PersonId,
            v.FullName,
            v.NationalNo,
            v.ImagePath,
            v.ClassName,
            v.CreatedByUsername));
    }
}

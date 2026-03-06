using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Application.Common.ResultPattern;
using DrivingLicenseManagementCenter.Domain.Entities;
using MediatR;

namespace DrivingLicenseManagementCenter.Application.Features.International.Queries.GetLicenseForInternational;

public class GetLicenseForInternationalQueryHandler(
    ILicenseRepository licenseRepository,
    IInternationalLicenseRepository internationalLicenseRepository)
    : IRequestHandler<GetLicenseForInternationalQuery, Result<LicenseDetailsDto>>
{
    public async Task<Result<LicenseDetailsDto>> Handle(
        GetLicenseForInternationalQuery request,
        CancellationToken cancellationToken)
    {
        // ── 1. Load the local license ──────────────────────────────────────
        var license = await licenseRepository.GetByIdWithDetailsAsync(
            request.LocalLicenseId, cancellationToken);

        if (license is null)
            return Result<LicenseDetailsDto>.NotFound("License", request.LocalLicenseId);

        // ── 2. Must be Class 3 (regular car) ──────────────────────────────
        if (license.LicenseClassId != LicenseClassConstants.RegularCar)
            return Result<LicenseDetailsDto>
                .BusinessRuleViolation("WRONG_LICENSE_CLASS",
                    "Only Class 3 (regular car) licenses are eligible for an international license.");

        // ── 3. Must be active ─────────────────────────────────────────────
        if (!license.IsActive)
            return Result<LicenseDetailsDto>
                .BusinessRuleViolation("LICENSE_INACTIVE",
                    "The local license must be active to issue an international license.");

        // ── 4. Must not be expired ────────────────────────────────────────
        if (license.ExpirationDate < DateTime.UtcNow)
            return Result<LicenseDetailsDto>
                .BusinessRuleViolation("LICENSE_EXPIRED",
                    "The local license is expired and cannot be used for an international license.");

        // ── 5. Must not be detained ───────────────────────────────────────
        bool isDetained = license.DetainedLicenses.Any(dl => !dl.IsReleased);
        if (isDetained)
            return Result<LicenseDetailsDto>
                .BusinessRuleViolation("LICENSE_DETAINED",
                    "The local license is currently detained.");

        // ── 6. Driver must not already have an active international license ─
        bool hasActiveInternational = await internationalLicenseRepository
            .HasActiveByDriverIdAsync(license.DriverId, cancellationToken);

        if (hasActiveInternational)
            return Result<LicenseDetailsDto>
                .BusinessRuleViolation("INTERNATIONAL_ALREADY_EXISTS",
                    "The driver already has an active international license.");

        // ── 7. Return full details from the view ──────────────────────────
        var view = await licenseRepository.GetViewByIdAsync(
            request.LocalLicenseId, cancellationToken);

        if (view is null)
            return Result<LicenseDetailsDto>.NotFound("License", request.LocalLicenseId);

        return Result<LicenseDetailsDto>.Success(MapToDto(view));
    }

    private static LicenseDetailsDto MapToDto(LicenseDetailsView v) => new(
        v.LicenseId,
        v.ApplicationId,
        v.IsActive,
        (int)v.IssueReason,
        v.IssueDate,
        v.ExpirationDate,
        v.LicenseNotes,
        v.LicensePaidFees,
        v.DriverId,
        v.DriverSince,
        v.PersonId,
        v.FullName,
        v.NationalNo,
        v.DateOfBirth,
        v.Gender.HasValue ? (int)v.Gender.Value : null,
        v.Address,
        v.Phone,
        v.Email,
        v.ImagePath,
        v.Nationality,
        v.ClassName,
        v.ClassDescription,
        v.IsDetained,
        v.CreatedByUsername);
}

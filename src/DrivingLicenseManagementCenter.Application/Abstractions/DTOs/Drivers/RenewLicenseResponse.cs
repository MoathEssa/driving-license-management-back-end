namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Drivers;

public record RenewLicenseResponse(
    int NewLicenseId,
    int NewApplicationId,
    int OldLicenseId,
    DateTime NewIssueDate,
    DateTime NewExpirationDate,
    decimal TotalFees);

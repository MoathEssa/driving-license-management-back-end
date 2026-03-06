namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.International;

public record InternationalLicenseViewDto(
    int InternationalLicenseId,
    int ApplicationId,
    int LocalLicenseId,
    int LocalApplicationId,
    DateTime IssueDate,
    DateTime ExpirationDate,
    bool IsActive,
    decimal PaidFees,
    int DriverId,
    string FullName,
    string? NationalNo,
    string? ImagePath,
    string? LocalLicenseClass,
    bool IsDetained,
    string? CreatedByUsername);

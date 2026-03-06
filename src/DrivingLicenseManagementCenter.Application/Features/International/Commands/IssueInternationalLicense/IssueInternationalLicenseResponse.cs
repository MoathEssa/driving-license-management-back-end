namespace DrivingLicenseManagementCenter.Application.Features.International.Commands.IssueInternationalLicense;

public record IssueInternationalLicenseResponse(
    int InternationalLicenseId,
    int ApplicationId,
    int LocalLicenseId,
    string DriverFullName,
    DateTime IssueDate,
    DateTime ExpirationDate,
    decimal PaidFees,
    bool IsActive);

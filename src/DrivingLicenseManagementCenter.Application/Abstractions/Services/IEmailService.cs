namespace DrivingLicenseManagementCenter.Application.Abstractions.Services;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default);
}

namespace DrivingLicenseManagementCenter.Application.Common.Settings;

public class SmtpSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 25;
    public bool EnableSsl { get; set; } = false;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string FromEmail { get; set; } = "noreply@dvld.local";
    public string FromName { get; set; } = "DVLD Management Center";
}

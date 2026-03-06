namespace DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;

public enum IssueReason : byte
{
    FirstTime = 1,
    Renew = 2,
    ReplacementForDamaged = 3,
    ReplacementForLost = 4
}

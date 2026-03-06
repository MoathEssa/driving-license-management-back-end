namespace DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Dashboard;

public record DashboardKpiDto(
    int TotalPeople,
    int TotalActiveUsers,
    int TotalDrivers,
    int TotalActiveLicenses,
    int TotalExpiredLicenses,
    int TotalActiveIntlLicenses,
    int TotalApplications,
    int ApplicationsThisMonth,
    int TotalTestsTaken,
    int TotalTestsPassed,
    int CurrentlyDetained,
    decimal TotalFineFeesCollected,
    decimal TotalFeesCollected,
    decimal FeesCollectedThisMonth
);

public record ApplicationByTypeDto(
    int ApplicationTypeId,
    string ApplicationTypeTitle,
    int Total,
    int Completed,
    int Cancelled,
    int Pending,
    decimal TotalFees
);

public record ApplicationByStatusDto(
    int Status,
    string StatusLabel,
    int Count
);

public record MonthlyTrendDto(
    int Year,
    int Month,
    string YearMonth,
    int TotalApplications,
    int Completed,
    decimal TotalFees
);

public record TestPassRateDto(
    int TestTypeId,
    string TestTypeTitle,
    int Total,
    int Passed,
    int Failed,
    decimal PassRatePct
);

public record LicenseByClassDto(
    int LicenseClassId,
    string ClassName,
    int Total,
    int Active,
    decimal TotalFees
);

public record LicenseByIssueReasonDto(
    int IssueReason,
    string IssueReasonLabel,
    int Count,
    decimal TotalFees
);

public record DetainStatsDto(
    int Total,
    int CurrentlyDetained,
    int Released,
    decimal TotalFines,
    decimal CollectedFines,
    decimal PendingFines
);

public record DashboardDto(
    DashboardKpiDto Kpis,
    IEnumerable<ApplicationByTypeDto> ApplicationsByType,
    IEnumerable<ApplicationByStatusDto> ApplicationsByStatus,
    IEnumerable<MonthlyTrendDto> MonthlyTrend,
    IEnumerable<TestPassRateDto> TestPassRates,
    IEnumerable<LicenseByClassDto> LicensesByClass,
    IEnumerable<LicenseByIssueReasonDto> LicensesByIssueReason,
    DetainStatsDto DetainStats
);

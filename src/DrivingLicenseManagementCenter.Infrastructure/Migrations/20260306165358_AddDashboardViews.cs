using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDashboardViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── 1. KPI Cards ─────────────────────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_KPIs AS
                SELECT
                    (SELECT COUNT(*)  FROM People)                                              AS TotalPeople,
                    (SELECT COUNT(*)  FROM AspNetUsers WHERE IsActive = 1)                      AS TotalActiveUsers,
                    (SELECT COUNT(*)  FROM Drivers)                                             AS TotalDrivers,
                    (SELECT COUNT(*)  FROM Licenses WHERE IsActive = 1)                         AS TotalActiveLicenses,
                    (SELECT COUNT(*)  FROM Licenses WHERE IsActive = 1 AND ExpirationDate < GETUTCDATE()) AS TotalExpiredLicenses,
                    (SELECT COUNT(*)  FROM InternationalLicenses WHERE IsActive = 1)            AS TotalActiveIntlLicenses,
                    (SELECT COUNT(*)  FROM Applications)                                        AS TotalApplications,
                    (SELECT COUNT(*)  FROM Applications
                     WHERE  MONTH(ApplicationDate) = MONTH(GETUTCDATE())
                       AND  YEAR(ApplicationDate)  = YEAR(GETUTCDATE()))                        AS ApplicationsThisMonth,
                    (SELECT COUNT(*)  FROM Tests)                                               AS TotalTestsTaken,
                    (SELECT COUNT(*)  FROM Tests WHERE TestResult = 1)                          AS TotalTestsPassed,
                    (SELECT COUNT(*)  FROM DetainedLicenses WHERE IsReleased = 0)               AS CurrentlyDetained,
                    (SELECT COUNT(*)  FROM DetainedLicenses WHERE IsReleased = 1)               AS TotalReleased,
                    (SELECT ISNULL(SUM(FineFees), 0) FROM DetainedLicenses)                     AS TotalFineFeesCollected,
                    (SELECT ISNULL(SUM(PaidFees), 0) FROM Applications WHERE ApplicationStatus = 3) AS TotalFeesCollected,
                    (SELECT ISNULL(SUM(PaidFees), 0) FROM Applications
                     WHERE  ApplicationStatus = 3
                       AND  MONTH(ApplicationDate) = MONTH(GETUTCDATE())
                       AND  YEAR(ApplicationDate)  = YEAR(GETUTCDATE()))                        AS FeesCollectedThisMonth;
            ");

            // ── 2. Applications by Type ────────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_ApplicationsByType AS
                SELECT
                    at.ApplicationTypeId,
                    at.ApplicationTypeTitle,
                    COUNT(a.ApplicationId)                                          AS TotalApplications,
                    SUM(CASE WHEN a.ApplicationStatus = 3 THEN 1 ELSE 0 END)       AS Completed,
                    SUM(CASE WHEN a.ApplicationStatus = 2 THEN 1 ELSE 0 END)       AS Cancelled,
                    SUM(CASE WHEN a.ApplicationStatus = 1 THEN 1 ELSE 0 END)       AS Pending,
                    ISNULL(SUM(a.PaidFees), 0)                                      AS TotalFeesCollected
                FROM ApplicationTypes at
                LEFT JOIN Applications a ON a.ApplicationTypeId = at.ApplicationTypeId
                GROUP BY at.ApplicationTypeId, at.ApplicationTypeTitle;
            ");

            // ── 3. Applications by Status ──────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_ApplicationsByStatus AS
                SELECT
                    ApplicationStatus,
                    CASE ApplicationStatus
                        WHEN 1 THEN 'New'
                        WHEN 2 THEN 'Cancelled'
                        WHEN 3 THEN 'Completed'
                    END                        AS StatusLabel,
                    COUNT(*)                   AS TotalApplications,
                    ISNULL(SUM(PaidFees), 0)   AS TotalFees
                FROM Applications
                GROUP BY ApplicationStatus;
            ");

            // ── 4. Monthly Trend ──────────────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_MonthlyTrend AS
                SELECT
                    YEAR(ApplicationDate)                   AS [Year],
                    MONTH(ApplicationDate)                  AS [Month],
                    FORMAT(ApplicationDate, 'yyyy-MM')      AS YearMonth,
                    COUNT(*)                                AS TotalApplications,
                    SUM(CASE WHEN ApplicationStatus = 3 THEN 1 ELSE 0 END) AS Completed,
                    ISNULL(SUM(PaidFees), 0)                AS TotalFees
                FROM Applications
                WHERE ApplicationDate >= DATEADD(MONTH, -12, DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1))
                GROUP BY
                    YEAR(ApplicationDate),
                    MONTH(ApplicationDate),
                    FORMAT(ApplicationDate, 'yyyy-MM');
            ");

            // ── 5. Test Pass Rates ─────────────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_TestPassRates AS
                SELECT
                    tt.TestTypeId,
                    tt.TestTypeTitle,
                    COUNT(t.TestId)                                                 AS TotalTests,
                    SUM(CASE WHEN t.TestResult = 1 THEN 1 ELSE 0 END)              AS Passed,
                    SUM(CASE WHEN t.TestResult = 0 THEN 1 ELSE 0 END)              AS Failed,
                    CASE WHEN COUNT(t.TestId) = 0 THEN 0
                         ELSE CAST(SUM(CASE WHEN t.TestResult = 1 THEN 1 ELSE 0 END) * 100.0
                              / COUNT(t.TestId) AS DECIMAL(5,2))
                    END                                                             AS PassRatePct
                FROM TestTypes tt
                LEFT JOIN TestAppointments ta ON ta.TestTypeId = tt.TestTypeId
                LEFT JOIN Tests            t  ON t.TestAppointmentId = ta.TestAppointmentId
                GROUP BY tt.TestTypeId, tt.TestTypeTitle;
            ");

            // ── 6. Licenses by Class ───────────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_LicensesByClass AS
                SELECT
                    lc.LicenseClassId,
                    lc.ClassName,
                    COUNT(l.LicenseId)                                               AS TotalLicenses,
                    SUM(CASE WHEN l.IsActive = 1 THEN 1 ELSE 0 END)                 AS ActiveLicenses,
                    SUM(CASE WHEN l.IsActive = 1 AND l.ExpirationDate < GETUTCDATE() THEN 1 ELSE 0 END) AS ExpiredLicenses,
                    ISNULL(SUM(l.PaidFees), 0)                                       AS TotalFeesCollected
                FROM LicenseClasses lc
                LEFT JOIN Licenses l ON l.LicenseClassId = lc.LicenseClassId
                GROUP BY lc.LicenseClassId, lc.ClassName;
            ");

            // ── 7. Licenses by Issue Reason ────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_LicensesByIssueReason AS
                SELECT
                    IssueReason,
                    CASE IssueReason
                        WHEN 1 THEN 'First Time'
                        WHEN 2 THEN 'Renewal'
                        WHEN 3 THEN 'Replacement - Damaged'
                        WHEN 4 THEN 'Replacement - Lost'
                    END                          AS IssueReasonLabel,
                    COUNT(*)                     AS TotalLicenses,
                    ISNULL(SUM(PaidFees), 0)     AS TotalFeesCollected
                FROM Licenses
                GROUP BY IssueReason;
            ");

            // ── 8. Expiring Licenses (next 90 days) ────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_ExpiringLicenses AS
                SELECT
                    l.LicenseId,
                    l.ExpirationDate,
                    DATEDIFF(DAY, GETUTCDATE(), l.ExpirationDate)   AS DaysUntilExpiry,
                    CASE
                        WHEN DATEDIFF(DAY, GETUTCDATE(), l.ExpirationDate) <= 30  THEN 'Within 30 Days'
                        WHEN DATEDIFF(DAY, GETUTCDATE(), l.ExpirationDate) <= 60  THEN 'Within 60 Days'
                        ELSE 'Within 90 Days'
                    END                                              AS ExpiryBucket,
                    lc.ClassName,
                    p.FirstName + ' ' + p.LastName                  AS DriverFullName,
                    p.NationalNo,
                    p.Phone
                FROM Licenses l
                JOIN LicenseClasses lc ON lc.LicenseClassId = l.LicenseClassId
                JOIN Drivers        d  ON d.DriverId        = l.DriverId
                JOIN People         p  ON p.PersonId        = d.PersonId
                WHERE l.IsActive = 1
                  AND l.ExpirationDate >= GETUTCDATE()
                  AND l.ExpirationDate <= DATEADD(DAY, 90, GETUTCDATE());
            ");

            // ── 9. Detain Stats ────────────────────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_DetainStats AS
                SELECT
                    COUNT(*)                                                        AS TotalDetained,
                    SUM(CASE WHEN IsReleased = 0 THEN 1 ELSE 0 END)                AS CurrentlyDetained,
                    SUM(CASE WHEN IsReleased = 1 THEN 1 ELSE 0 END)                AS TotalReleased,
                    ISNULL(SUM(FineFees), 0)                                        AS TotalFineFeesCollected,
                    ISNULL(SUM(CASE WHEN IsReleased = 1 THEN FineFees ELSE 0 END), 0) AS CollectedFines,
                    ISNULL(SUM(CASE WHEN IsReleased = 0 THEN FineFees ELSE 0 END), 0) AS PendingFines,
                    AVG(CASE WHEN IsReleased = 1
                             THEN DATEDIFF(DAY, DetainDate, ReleaseDate)
                             ELSE NULL END)                                         AS AvgDaysDetained
                FROM DetainedLicenses;
            ");

            // ── 10. Monthly Revenue Breakdown ──────────────────────────────
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_Dashboard_RevenueByMonth AS
                SELECT
                    YEAR(a.ApplicationDate)              AS [Year],
                    MONTH(a.ApplicationDate)             AS [Month],
                    FORMAT(a.ApplicationDate, 'yyyy-MM') AS YearMonth,
                    at.ApplicationTypeTitle,
                    COUNT(a.ApplicationId)               AS ApplicationCount,
                    ISNULL(SUM(a.PaidFees), 0)           AS TotalFees
                FROM Applications a
                JOIN ApplicationTypes at ON at.ApplicationTypeId = a.ApplicationTypeId
                WHERE a.ApplicationStatus = 3
                  AND a.ApplicationDate >= DATEADD(MONTH, -12,
                      DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1))
                GROUP BY
                    YEAR(a.ApplicationDate),
                    MONTH(a.ApplicationDate),
                    FORMAT(a.ApplicationDate, 'yyyy-MM'),
                    at.ApplicationTypeTitle;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "784281bb-bea3-4cfa-a3ed-c1a8b512d3b6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "4b8807d2-5ac1-485b-b24d-3eab7c20701d");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_RevenueByMonth;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_DetainStats;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_ExpiringLicenses;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_LicensesByIssueReason;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_LicensesByClass;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_TestPassRates;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_MonthlyTrend;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_ApplicationsByStatus;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_ApplicationsByType;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_KPIs;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "8db9067e-f3cc-4694-8ef5-985a95259a98");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "bf692722-3011-4708-ad0f-fb1146cfbe82");
        }
    }
}

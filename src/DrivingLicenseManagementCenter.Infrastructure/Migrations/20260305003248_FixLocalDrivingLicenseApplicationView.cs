using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixLocalDrivingLicenseApplicationView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Recreate the view to expose both LocalDrivingLicenseApplicationId
            // and the real ApplicationId from the Applications table.
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_LocalDrivingLicenseApplicationsWithPassedTests;");

            migrationBuilder.Sql(@"
CREATE VIEW dbo.vw_LocalDrivingLicenseApplicationsWithPassedTests
AS
WITH Passed AS (
    SELECT
        ta.LocalDrivingLicenseApplicationId,
        COUNT(*) AS PassedTests
    FROM TestAppointments ta
    JOIN Tests t
      ON t.TestAppointmentId = ta.TestAppointmentId
    WHERE t.TestResult = 1
    GROUP BY ta.LocalDrivingLicenseApplicationId
)
SELECT
    ldla.LocalDrivingLicenseApplicationId,
    a.ApplicationId,
    lc.ClassName                          AS DrivingClass,
    p.NationalNo,
    CONCAT(
        p.FirstName, ' ',
        ISNULL(p.SecondName, ''), ' ',
        ISNULL(p.ThirdName,  ''), ' ',
        p.LastName
    )                                     AS FullName,
    ISNULL(ps.PassedTests, 0)             AS PassedTests,
    a.ApplicationStatus                   AS Status
FROM LocalDrivingLicenseApplications ldla
JOIN Applications a
  ON a.ApplicationId = ldla.ApplicationId
JOIN People p
  ON p.PersonId = a.ApplicantPersonId
JOIN LicenseClasses lc
  ON lc.LicenseClassId = ldla.LicenseClassId
LEFT JOIN Passed ps
  ON ps.LocalDrivingLicenseApplicationId = ldla.LocalDrivingLicenseApplicationId;
");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "28cc11c8-600f-47fb-a308-324d1a9f8c17");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f3f319cf-0102-4c93-9941-2acda4602c79");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restore original view (single ApplicationId aliased from LocalDrivingLicenseApplicationId)
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_LocalDrivingLicenseApplicationsWithPassedTests;");

            migrationBuilder.Sql(@"
CREATE VIEW dbo.vw_LocalDrivingLicenseApplicationsWithPassedTests
AS
WITH Passed AS (
    SELECT
        ta.LocalDrivingLicenseApplicationId,
        COUNT(*) AS PassedTests
    FROM TestAppointments ta
    JOIN Tests t
      ON t.TestAppointmentId = ta.TestAppointmentId
    WHERE t.TestResult = 1
    GROUP BY ta.LocalDrivingLicenseApplicationId
)
SELECT
    ldla.LocalDrivingLicenseApplicationId AS ApplicationId,
    lc.ClassName                          AS DrivingClass,
    p.NationalNo,
    CONCAT(
        p.FirstName, ' ',
        ISNULL(p.SecondName, ''), ' ',
        ISNULL(p.ThirdName,  ''), ' ',
        p.LastName
    )                                     AS FullName,
    ISNULL(ps.PassedTests, 0)             AS PassedTests,
    a.ApplicationStatus                   AS Status
FROM LocalDrivingLicenseApplications ldla
JOIN Applications a
  ON a.ApplicationId = ldla.ApplicationId
JOIN People p
  ON p.PersonId = a.ApplicantPersonId
JOIN LicenseClasses lc
  ON lc.LicenseClassId = ldla.LicenseClassId
LEFT JOIN Passed ps
  ON ps.LocalDrivingLicenseApplicationId = ldla.LocalDrivingLicenseApplicationId;
");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a07f14b7-4833-4f55-a9fd-5fbb039bacd6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "6da222dd-d030-4136-b2ed-1ddf0a7a48c8");
        }
    }
}

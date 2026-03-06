using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalDrivingLicenseView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "8e24db7a-18da-48f7-89f1-8ea874fa42d1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c169c61f-b6b6-454e-ab33-f04a7c05a825");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_LocalDrivingLicenseApplicationsWithPassedTests;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "4b0563d0-5284-45af-a5f4-7030f0a5947a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "0ffe26c8-b2cf-4d46-bd3a-c2ce606f84fc");
        }
    }
}

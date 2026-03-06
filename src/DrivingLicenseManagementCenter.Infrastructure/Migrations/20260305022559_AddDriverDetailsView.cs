using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverDetailsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE VIEW dbo.vw_DriverDetails
AS
SELECT
    d.DriverId,
    d.PersonId,
    d.CreatedDate,
    CONCAT(
        p.FirstName,
        CASE WHEN p.SecondName IS NOT NULL AND p.SecondName <> '' THEN ' ' + p.SecondName ELSE '' END,
        CASE WHEN p.ThirdName  IS NOT NULL AND p.ThirdName  <> '' THEN ' ' + p.ThirdName  ELSE '' END,
        ' ' + p.LastName
    )                AS FullName,
    p.NationalNo,
    p.DateOfBirth,
    p.Gender,
    p.Address,
    p.Phone,
    p.Email,
    p.ImagePath,
    c.CountryName    AS Nationality
FROM Drivers d
JOIN  People   p ON p.PersonId  = d.PersonId
LEFT JOIN Countries c ON c.CountryId = p.NationalityCountryId;
");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "607589d5-9fd0-4c37-b96f-5e210260ae91");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "2289c6bd-ccef-4f18-bc08-c66693eef515");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_DriverDetails;");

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
    }
}

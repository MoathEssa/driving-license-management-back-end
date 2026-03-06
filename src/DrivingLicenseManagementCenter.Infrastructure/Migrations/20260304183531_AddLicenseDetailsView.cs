using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLicenseDetailsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.Sql(@"
CREATE VIEW dbo.vw_LicenseDetails
AS
SELECT
    -- License
    l.LicenseId,
    l.ApplicationId,
    l.PaidFees           AS LicensePaidFees,
    l.IsActive,
    l.IssueReason,
    l.IssueDate,
    l.ExpirationDate,
    l.Notes              AS LicenseNotes,

    -- Driver
    d.DriverId,
    d.CreatedDate        AS DriverSince,

    -- Person
    p.PersonId,
    p.NationalNo,
    CONCAT(
        p.FirstName,
        CASE WHEN p.SecondName IS NOT NULL AND p.SecondName <> '' THEN ' ' + p.SecondName ELSE '' END,
        CASE WHEN p.ThirdName  IS NOT NULL AND p.ThirdName  <> '' THEN ' ' + p.ThirdName  ELSE '' END,
        ' ' + p.LastName
    )                    AS FullName,
    p.DateOfBirth,
    p.Gender,
    p.Address,
    p.Phone,
    p.Email,
    p.ImagePath,

    -- Nationality
    c.CountryName        AS Nationality,

    -- License class
    lc.ClassName,
    lc.ClassDescription,

    -- Detained flag: 1 if any un-released detain exists
    CASE WHEN EXISTS (
        SELECT 1 FROM DetainedLicenses dl
        WHERE dl.LicenseId = l.LicenseId
          AND dl.IsReleased = 0
    ) THEN CAST(1 AS bit)
      ELSE CAST(0 AS bit)
    END                  AS IsDetained,

    -- Issued by (username of the user who created the license)
    u.UserName           AS CreatedByUsername

FROM Licenses l
JOIN Drivers        d  ON l.DriverId        = d.DriverId
JOIN People         p  ON d.PersonId        = p.PersonId
JOIN LicenseClasses lc ON l.LicenseClassId  = lc.LicenseClassId
JOIN AspNetUsers    u  ON l.CreatedByUserId  = u.Id
LEFT JOIN Countries c  ON p.NationalityCountryId = c.CountryId;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_LicenseDetails;");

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
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDetainedLicenseDetailsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_DetainedLicenseDetails AS
                SELECT
                    dl.DetainId,
                    dl.LicenseId,
                    dl.DetainDate,
                    dl.FineFees,
                    dl.IsReleased,
                    dl.ReleaseDate,
                    dl.ReleaseApplicationId,
                    ld.DriverId,
                    ld.PersonId,
                    ld.FullName,
                    ld.NationalNo,
                    ld.ImagePath,
                    ld.ClassName,
                    ld.IsActive,
                    ld.IssueDate,
                    ld.ExpirationDate,
                    ld.LicensePaidFees,
                    cu.UserName AS CreatedByUsername,
                    ru.UserName AS ReleasedByUsername
                FROM  dbo.DetainedLicenses dl
                JOIN  dbo.vw_LicenseDetails ld ON ld.LicenseId = dl.LicenseId
                JOIN  dbo.AspNetUsers       cu ON cu.Id         = dl.CreatedByUserId
                LEFT JOIN dbo.AspNetUsers   ru ON ru.Id         = dl.ReleasedByUserId;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "54024c24-e6ee-498b-ba52-f562ba95aeab");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "1a3e42c7-d818-4bcf-90b5-f72e8ab82da8");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_DetainedLicenseDetails;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e1c40236-7055-494b-8298-cebc2f95167d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "0bbed827-e501-4d1f-adfb-732fab78598b");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDetainedLicenseViewAddAppId : Migration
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
                    ld.ApplicationId AS LicenseApplicationId,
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
                value: "8db9067e-f3cc-4694-8ef5-985a95259a98");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "bf692722-3011-4708-ad0f-fb1146cfbe82");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert to version without LicenseApplicationId
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_DetainedLicenseDetails AS
                SELECT
                    dl.DetainId, dl.LicenseId, dl.DetainDate, dl.FineFees,
                    dl.IsReleased, dl.ReleaseDate, dl.ReleaseApplicationId,
                    ld.DriverId, ld.PersonId, ld.FullName, ld.NationalNo, ld.ImagePath,
                    ld.ClassName, ld.IsActive, ld.IssueDate, ld.ExpirationDate, ld.LicensePaidFees,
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
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIntlViewAddIsDetained : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_InternationalLicenseDetails AS
                SELECT
                    il.InternationalLicenseId,
                    il.ApplicationId,
                    il.LocalLicenseId,
                    ld.ApplicationId    AS LocalApplicationId,
                    il.IssueDate,
                    il.ExpirationDate,
                    il.IsActive,
                    il.PaidFees,
                    ld.DriverId,
                    ld.FullName,
                    ld.NationalNo,
                    ld.ImagePath,
                    ld.ClassName        AS LocalLicenseClass,
                    ld.IsDetained,
                    u.UserName          AS CreatedByUsername
                FROM  dbo.InternationalLicenses il
                JOIN  dbo.vw_LicenseDetails    ld ON ld.LicenseId = il.LocalLicenseId
                JOIN  dbo.AspNetUsers           u  ON u.Id        = il.CreatedByUserId;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "2e823c53-ccc7-4461-9b2d-ff54ffce48c8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c59c3044-8967-4aa2-939f-238b1a699f1b");
        }
    }
}

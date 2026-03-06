using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalApplicationIdToIntlView : Migration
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
                    ld.ApplicationId AS LocalApplicationId,
                    il.IssueDate,
                    il.ExpirationDate,
                    il.IsActive,
                    il.PaidFees,
                    ld.DriverId,
                    ld.FullName,
                    ld.NationalNo,
                    ld.ImagePath,
                    ld.ClassName  AS LocalLicenseClass,
                    u.UserName    AS CreatedByUsername
                FROM  dbo.InternationalLicenses il
                JOIN  dbo.vw_LicenseDetails    ld ON ld.LicenseId = il.LocalLicenseId
                JOIN  dbo.AspNetUsers           u  ON u.Id        = il.CreatedByUserId;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert view to version without LocalApplicationId
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_InternationalLicenseDetails AS
                SELECT
                    il.InternationalLicenseId,
                    il.ApplicationId,
                    il.LocalLicenseId,
                    il.IssueDate,
                    il.ExpirationDate,
                    il.IsActive,
                    il.PaidFees,
                    ld.DriverId,
                    ld.FullName,
                    ld.NationalNo,
                    ld.ImagePath,
                    ld.ClassName  AS LocalLicenseClass,
                    u.UserName    AS CreatedByUsername
                FROM  dbo.InternationalLicenses il
                JOIN  dbo.vw_LicenseDetails    ld ON ld.LicenseId = il.LocalLicenseId
                JOIN  dbo.AspNetUsers           u  ON u.Id        = il.CreatedByUserId;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "fdc0734a-0e2a-4673-a013-5c9672aa609e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "4148e967-6541-4279-89a3-9f6b53cb099d");
        }
    }
}

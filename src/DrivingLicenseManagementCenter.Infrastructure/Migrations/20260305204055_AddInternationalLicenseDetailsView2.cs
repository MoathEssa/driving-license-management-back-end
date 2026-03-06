using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInternationalLicenseDetailsView2 : Migration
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_InternationalLicenseDetails;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a7b33d77-f75d-4216-90de-c5f082b85d60");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "effa547b-9aeb-46ae-b319-f03d965cba4c");
        }
    }
}

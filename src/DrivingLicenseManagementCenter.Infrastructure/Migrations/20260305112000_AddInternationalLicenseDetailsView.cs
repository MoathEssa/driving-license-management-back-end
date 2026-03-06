using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrivingLicenseManagementCenter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInternationalLicenseDetailsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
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
                FROM  dbo.InternationalLicenses  il
                JOIN  dbo.vw_LicenseDetails      ld ON ld.LicenseId = il.LocalLicenseId
                JOIN  dbo.AspNetUsers            u  ON u.Id         = il.CreatedByUserId;
                """);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_InternationalLicenseDetails;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "80b2b647-5249-4f1f-ac34-dec85910cafb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "3ae2592a-4487-4051-8a7f-577d7850f4b2");
        }
    }
}

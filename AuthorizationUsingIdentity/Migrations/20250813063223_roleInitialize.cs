using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthorizationUsingIdentity.Migrations
{
    /// <inheritdoc />
    public partial class roleInitialize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "258f7243-22e7-4b64-b4b0-08826b24d83e", null, "Admin", "ADMIN" },
                    { "7b302a56-fe09-496c-b032-b5cf31ec0203", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "258f7243-22e7-4b64-b4b0-08826b24d83e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7b302a56-fe09-496c-b032-b5cf31ec0203");
        }
    }
}

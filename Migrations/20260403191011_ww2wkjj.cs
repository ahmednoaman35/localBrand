using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlvckDistrict.API.Migrations
{
    /// <inheritdoc />
    public partial class ww2wkjj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "Name", "PasswordHash", "Phone", "Role" },
                values: new object[] { 12, null, new DateTime(2026, 4, 3, 19, 10, 10, 782, DateTimeKind.Utc).AddTicks(378), "admin@example.com", "Super Admin", "hashedpassword", null, "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}

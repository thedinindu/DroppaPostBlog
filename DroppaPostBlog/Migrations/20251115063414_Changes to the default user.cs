using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DroppaPostBlog.Migrations
{
    /// <inheritdoc />
    public partial class Changestothedefaultuser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 15, 6, 27, 10, 507, DateTimeKind.Utc).AddTicks(1463));
        }
    }
}

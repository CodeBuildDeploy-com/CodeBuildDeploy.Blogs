using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePostModifiedDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("26d005b9-5505-4646-9194-cd8358817ac8"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("26d005b9-5505-4646-9194-cd8358817ac8"),
                column: "Modified",
                value: new DateTime(2024, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"),
                column: "Modified",
                value: new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"),
                column: "Modified",
                value: new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}

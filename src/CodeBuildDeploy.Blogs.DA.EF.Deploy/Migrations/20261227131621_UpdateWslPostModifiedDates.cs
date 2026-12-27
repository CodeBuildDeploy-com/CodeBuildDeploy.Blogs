using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWslPostModifiedDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"),
                column: "Modified",
                value: new DateTime(2021, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"),
                column: "Modified",
                value: new DateTime(2021, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"),
                column: "Modified",
                value: new DateTime(2024, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"),
                column: "Modified",
                value: new DateTime(2024, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}

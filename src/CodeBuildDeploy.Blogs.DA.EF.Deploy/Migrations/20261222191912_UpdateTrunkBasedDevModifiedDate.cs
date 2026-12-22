using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTrunkBasedDevModifiedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("3e54714a-521d-484c-871c-a85ab52642ea"),
                column: "Modified",
                value: new DateTime(2024, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("3e54714a-521d-484c-871c-a85ab52642ea"),
                column: "Modified",
                value: new DateTime(2021, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}

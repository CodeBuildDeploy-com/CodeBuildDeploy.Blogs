using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class RenameCodingAgentsPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"),
                column: "Title",
                value: "Coding agents and models");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"),
                column: "Title",
                value: "Coding Agents");
        }
    }
}

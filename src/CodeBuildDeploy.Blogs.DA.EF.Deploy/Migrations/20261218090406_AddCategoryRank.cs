using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryRank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Rank",
                schema: "blg",
                table: "Category",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"),
                column: "Rank",
                value: 10);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"),
                column: "Rank",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"),
                column: "Rank",
                value: 30);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rank",
                schema: "blg",
                table: "Category");
        }
    }
}

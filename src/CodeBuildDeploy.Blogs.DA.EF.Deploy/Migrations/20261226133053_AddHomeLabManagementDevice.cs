using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeLabManagementDevice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabManagementDevice", "A Beelink BT3 Pro running Debian provides a local console and SSH access for maintaining the HomeLab, with zsh, kmscon, Git and Codex.", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 40, "A Beelink BT3 Pro for HomeLab maintenance", "Management Device", "homelab-management-device" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"));
        }
    }
}

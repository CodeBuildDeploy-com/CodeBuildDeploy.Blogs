using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddWindowsSshServerPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "WindowsSshServer", "Set up Windows 11's built-in OpenSSH Server feature, use PowerShell 7 as the SSH shell, and fix the Codex launcher for remote sessions.", new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 55, "Windows OpenSSH and PowerShell over SSH", "SSH server on Windows", "windows-ssh-server" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"));
        }
    }
}

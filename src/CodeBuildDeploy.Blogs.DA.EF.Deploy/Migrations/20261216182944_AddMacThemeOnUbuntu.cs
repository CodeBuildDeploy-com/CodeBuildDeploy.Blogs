using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddMacThemeOnUbuntu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "MacThemeOnUbuntu", "How I set up WhiteSur on Ubuntu 26.04 and wrote a Bash command to switch GNOME Shell, GTK apps and icons together.", null, new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Switching WhiteSur between light and dark", "Mac theme on Ubuntu", "mac-theme-on-ubuntu" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[] { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"));
        }
    }
}

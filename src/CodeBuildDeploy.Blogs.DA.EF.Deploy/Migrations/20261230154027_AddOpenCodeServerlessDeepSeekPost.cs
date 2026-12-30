using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddOpenCodeServerlessDeepSeekPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "OpenCodeServerlessDeepSeek", "Install OpenCode on Windows, configure Microsoft Foundry and Fireworks AI, and switch between serverless DeepSeek models in the terminal.", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 70, "OpenCode on Windows with Microsoft Foundry and Fireworks AI", "OpenCode with serverless DeepSeek models", "opencode-serverless-deepseek" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("b71ce019-8929-456a-a4da-101585f13d92"));
        }
    }
}

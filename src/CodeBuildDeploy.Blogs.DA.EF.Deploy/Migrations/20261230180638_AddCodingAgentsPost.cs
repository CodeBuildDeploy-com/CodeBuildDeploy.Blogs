using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddCodingAgentsPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("b71ce019-8929-456a-a4da-101585f13d92"),
                column: "Rank",
                value: 5);

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "CodingAgents", "How agentic coding works in OpenCode, Claude Code and Codex, how to compare coding models, and when to use cloud inference, a subscription or local hardware.", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "Terminal agents, coding models and hosting", "Coding Agents", "coding-agents" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("f4547542-2b7f-4f9e-8a30-01850657a6b2") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("b71ce019-8929-456a-a4da-101585f13d92"),
                column: "Rank",
                value: 70);
        }
    }
}

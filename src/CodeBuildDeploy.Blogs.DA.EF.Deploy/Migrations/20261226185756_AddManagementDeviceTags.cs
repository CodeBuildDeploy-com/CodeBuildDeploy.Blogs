using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddManagementDeviceTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("3e206ed5-3029-4883-bd83-34ee90c96745") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("88131551-e717-47f9-b33d-b985427ae9ee") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33") }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("4d956b78-210d-400a-bd9a-d1278da64252"), "Debian Linux distribution", "Debian" },
                    { new Guid("e13f38d0-5517-41f5-bdab-89b743709e90"), "Z shell and shell configuration", "zsh" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("4d956b78-210d-400a-bd9a-d1278da64252") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("e13f38d0-5517-41f5-bdab-89b743709e90") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("3e206ed5-3029-4883-bd83-34ee90c96745") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("4d956b78-210d-400a-bd9a-d1278da64252") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("88131551-e717-47f9-b33d-b985427ae9ee") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("e13f38d0-5517-41f5-bdab-89b743709e90") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("4d956b78-210d-400a-bd9a-d1278da64252"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("e13f38d0-5517-41f5-bdab-89b743709e90"));
        }
    }
}

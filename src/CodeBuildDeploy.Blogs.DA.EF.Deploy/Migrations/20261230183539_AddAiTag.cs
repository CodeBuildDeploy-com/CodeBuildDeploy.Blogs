using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddAiTag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("2017a12c-71c7-4230-9939-10b865e9b916"), "Artificial intelligence, coding agents, and machine learning in practice", "AI" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("2017a12c-71c7-4230-9939-10b865e9b916") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("2017a12c-71c7-4230-9939-10b865e9b916"));
        }
    }
}

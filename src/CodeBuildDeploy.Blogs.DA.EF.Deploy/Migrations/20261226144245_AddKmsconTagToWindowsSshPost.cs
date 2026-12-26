using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddKmsconTagToWindowsSshPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33"), "Linux userspace virtual console", "kmscon" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("ffce6d7e-cf8e-47ca-ae51-64e84db7be33"));
        }
    }
}

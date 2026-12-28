using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeLabImmichPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabImmich", "How the HomeLab runs Immich in a Proxmox container, indexes a NAS-backed photo library and uses Python to rebuild albums from the existing folder structure.", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 70, "NAS photo library and Python album imports", "Immich", "homelab-immich" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("fecef25a-9a1e-4ea8-b987-fec7597b6a00"), "Immich photo and video management", "Immich" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") },
                    { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("f5bc44bf-f42e-447d-8bed-ee6aa59061e3") },
                    { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("fecef25a-9a1e-4ea8-b987-fec7597b6a00") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("f5bc44bf-f42e-447d-8bed-ee6aa59061e3") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"), new Guid("fecef25a-9a1e-4ea8-b987-fec7597b6a00") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("8adbdd78-c595-4cab-b316-a981fbc87110"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("fecef25a-9a1e-4ea8-b987-fec7597b6a00"));
        }
    }
}

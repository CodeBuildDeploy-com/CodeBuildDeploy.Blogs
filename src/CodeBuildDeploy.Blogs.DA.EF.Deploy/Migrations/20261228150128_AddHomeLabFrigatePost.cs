using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeLabFrigatePost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabFrigate", "How the HomeLab runs ten cameras with Frigate on a Debian 13 VM, using Docker, Radeon video decoding, USB Coral detection and a tuned Frigate+ model.", new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 50, "Frigate on Debian with Coral and Radeon", "Home surveillance with Frigate", "homelab-frigate" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b"), "Frigate network video recorder and local object detection", "Frigate" },
                    { new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f"), "Google Coral Edge TPU accelerators", "Coral" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("4d956b78-210d-400a-bd9a-d1278da64252") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b") },
                    { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("4d956b78-210d-400a-bd9a-d1278da64252") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("8df60d46-9a9d-46e1-b90d-d9bac8110ef7") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"), new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d59f4784-4144-4ead-a1b7-ee829a52903b"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("fcf1a051-9d46-4f51-bc17-4f19aa7ee28f"));
        }
    }
}

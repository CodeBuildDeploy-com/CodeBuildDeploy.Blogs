using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkstationSetupTags : Migration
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
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7"), "Windows Subsystem for Linux", "WSL" },
                    { new Guid("3e206ed5-3029-4883-bd83-34ee90c96745"), "Oh My Posh shell prompt themes", "Oh My Posh" },
                    { new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083"), "GNOME desktop and shell customization", "GNOME" },
                    { new Guid("88131551-e717-47f9-b33d-b985427ae9ee"), "Secure Shell and OpenSSH", "SSH" },
                    { new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54"), "OpenAI Codex and its command-line interface", "Codex" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("88131551-e717-47f9-b33d-b985427ae9ee") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("3e206ed5-3029-4883-bd83-34ee90c96745") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") },
                    { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("88131551-e717-47f9-b33d-b985427ae9ee") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("2a0b3209-f46c-45fe-b7d6-8824a09f9504") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("6961e675-7008-46a5-a75d-1c473ada45ea") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("03bbd02b-0b2c-4eff-9874-8561b8bbcafa") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("3e206ed5-3029-4883-bd83-34ee90c96745") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("45485ccf-cc1c-40c2-ac9b-c74a17cc2711") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"), new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("260bdd07-b95f-469b-a58a-ff3c02223ff7"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("3e206ed5-3029-4883-bd83-34ee90c96745"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("7000cfed-9064-4de6-a9d2-2cddd72af083"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("88131551-e717-47f9-b33d-b985427ae9ee"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("f185d5ed-dd0f-44ad-a693-d8b95d23ec54"));
        }
    }
}

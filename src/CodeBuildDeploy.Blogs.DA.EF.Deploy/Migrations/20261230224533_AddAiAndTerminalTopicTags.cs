using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddAiAndTerminalTopicTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2"), "Hosted model inference through Fireworks AI", "Fireworks AI" },
                    { new Guid("538063db-7710-4d42-b977-bd261b228fe1"), "Anthropic Claude models, Claude Code, and hosted Claude inference", "Claude" },
                    { new Guid("5fe13ace-f069-41d9-90b0-3636d41b1d02"), "Managed model inference through Amazon Bedrock on AWS", "Amazon Bedrock" },
                    { new Guid("7103c347-df75-4c81-9237-d99eacb932a4"), "DeepSeek models for coding and reasoning", "DeepSeek" },
                    { new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14"), "The OpenCode terminal coding agent and its model providers", "OpenCode" },
                    { new Guid("8893bb21-5df6-4d65-98a7-1ab052ee7708"), "Google Antigravity and its terminal coding agent", "Antigravity" },
                    { new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41"), "Terminal applications, shells, and command-line workflows", "Terminal" },
                    { new Guid("e16eeca7-0dd6-4459-a2fc-e535202baa33"), "Running AI models locally, including hardware and runtime choices", "Local Inference" },
                    { new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a"), "Deploying and using AI models in Microsoft Foundry on Azure", "Microsoft Foundry" },
                    { new Guid("fd6823d1-cc1d-49c0-b960-2df7c09acd5b"), "Google Gemini models, hosted inference, and Google AI plans", "Gemini" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("538063db-7710-4d42-b977-bd261b228fe1") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("5fe13ace-f069-41d9-90b0-3636d41b1d02") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("7103c347-df75-4c81-9237-d99eacb932a4") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("8893bb21-5df6-4d65-98a7-1ab052ee7708") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("e16eeca7-0dd6-4459-a2fc-e535202baa33") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a") },
                    { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("fd6823d1-cc1d-49c0-b960-2df7c09acd5b") },
                    { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("538063db-7710-4d42-b977-bd261b228fe1") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a") },
                    { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("7103c347-df75-4c81-9237-d99eacb932a4") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a") },
                    { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") },
                    { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("538063db-7710-4d42-b977-bd261b228fe1") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("5fe13ace-f069-41d9-90b0-3636d41b1d02") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("7103c347-df75-4c81-9237-d99eacb932a4") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("8893bb21-5df6-4d65-98a7-1ab052ee7708") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("e16eeca7-0dd6-4459-a2fc-e535202baa33") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("06bb067c-62a0-4f66-8ac7-50dc3e880279"), new Guid("fd6823d1-cc1d-49c0-b960-2df7c09acd5b") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("07a35405-be1e-40b9-b243-ef4f9d2da431"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("538063db-7710-4d42-b977-bd261b228fe1") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("26d005b9-5505-4646-9194-cd8358817ac8"), new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("84c2efc6-ba79-427b-bcf2-aa95f9c04909"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("7103c347-df75-4c81-9237-d99eacb932a4") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("b71ce019-8929-456a-a4da-101585f13d92"), new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"), new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("08b8adf7-7861-4bd9-bad2-4bc17b7244f2"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("538063db-7710-4d42-b977-bd261b228fe1"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("5fe13ace-f069-41d9-90b0-3636d41b1d02"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("7103c347-df75-4c81-9237-d99eacb932a4"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("74a794aa-a6af-4a16-98c9-6beb31a3da14"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("8893bb21-5df6-4d65-98a7-1ab052ee7708"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("a8dddd37-54ca-45ff-b133-95eb8519dd41"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("e16eeca7-0dd6-4459-a2fc-e535202baa33"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("fc29dfc0-ee51-41d3-bdea-3a5bca88149a"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("fd6823d1-cc1d-49c0-b960-2df7c09acd5b"));
        }
    }
}

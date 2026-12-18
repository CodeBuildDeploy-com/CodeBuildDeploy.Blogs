using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddPostRank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Rank",
                schema: "blg",
                table: "Post",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("0b7fe257-0429-4da1-94a2-89dbaa0aa583"),
                column: "Rank",
                value: 40);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("26d005b9-5505-4646-9194-cd8358817ac8"),
                column: "Rank",
                value: 60);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("30c34d37-a663-4879-a294-e1b78431d611"),
                column: "Rank",
                value: 70);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("3e54714a-521d-484c-871c-a85ab52642ea"),
                column: "Rank",
                value: 30);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"),
                column: "Rank",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("6181d9cc-ef13-42b3-aa66-ef2dc5b54fae"),
                column: "Rank",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"),
                column: "Rank",
                value: 30);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("c5fecdc6-549a-41ce-ad63-fc8db2ab4e01"),
                column: "Rank",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("ca8d885a-3a24-4c5b-bb33-61a7956b8996"),
                column: "Rank",
                value: 50);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("cd018418-5306-418e-9469-d137d38f3395"),
                column: "Rank",
                value: 10);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d1ef2a8d-07bd-49cf-a785-a727567e9fc9"),
                column: "Rank",
                value: 30);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("d8632d22-eb92-41a6-b3c4-dc1235846084"),
                column: "Rank",
                value: 10);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"),
                column: "Rank",
                value: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rank",
                schema: "blg",
                table: "Post");
        }
    }
}

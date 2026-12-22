using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNewPostModifiedDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("cd018418-5306-418e-9469-d137d38f3395"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"),
                column: "Modified",
                value: new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"),
                column: "Modified",
                value: null);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"),
                column: "Modified",
                value: null);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("cd018418-5306-418e-9469-d137d38f3395"),
                column: "Modified",
                value: null);

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("e0e88c62-c3bf-4ad4-8875-f57f89bc918c"),
                column: "Modified",
                value: null);
        }
    }
}

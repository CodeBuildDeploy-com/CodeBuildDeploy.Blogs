using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddProxmoxClusterZfsTag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9"), "ZFS filesystems, storage pools and snapshots", "ZFS" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[] { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"), new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("9b4f494d-7621-483b-87a9-fbb68d480ff9"));
        }
    }
}

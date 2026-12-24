using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProxmoxClusterDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"),
                columns: new[] { "Description", "ShortDescription" },
                values: new object[] { "The HomeLabs three-node Proxmox cluster, runs home automation, media services, surveillance and workstations", "HomeLab Proxmox cluster setup" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("5229849a-3b83-4b6e-b75d-f0a2153e2a08"),
                columns: new[] { "Description", "ShortDescription" },
                values: new object[] { "How I use a three-node Proxmox cluster to run home automation, media services, cameras and development workstations.", "Virtualization, storage and backups" });
        }
    }
}

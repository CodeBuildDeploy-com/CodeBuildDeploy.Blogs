using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNetworkAndEdgeDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("cd018418-5306-418e-9469-d137d38f3395"),
                columns: new[] { "Description", "ShortDescription" },
                values: new object[] { "The heart of the HomeLab setup is a NanoPI R6s router, running FriendlyElecs OpenWRT variant, WireGuard, Docker, Pi-Hole, NGinx, a secondary PI-Hole on a Raspberry PI 3, all supporting both the 2.5Gb office and 1Gb house networks", "Homelab routing, DNS and private ingress" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("cd018418-5306-418e-9469-d137d38f3395"),
                columns: new[] { "Description", "ShortDescription" },
                values: new object[] { "How I run the HomeLab network and publish the CodeBuildDeploy dev sites through a private connection to Azure.", "Routing, DNS and private ingress" });
        }
    }
}

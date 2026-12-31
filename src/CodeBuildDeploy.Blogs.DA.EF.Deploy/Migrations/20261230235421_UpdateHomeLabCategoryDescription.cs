using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHomeLabCategoryDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"),
                column: "Description",
                value: "Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.\n\nHere’s how I set up my network, run my software on Proxmox and connect the lab to Azure for CodeBuildDeploy.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"),
                column: "Description",
                value: "Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.\n\nHere’s how I set up my network, run development environments on Proxmox and connect the lab to Azure for CodeBuildDeploy.");
        }
    }
}

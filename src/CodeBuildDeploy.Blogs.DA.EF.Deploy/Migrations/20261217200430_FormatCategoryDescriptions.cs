using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class FormatCategoryDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"),
                column: "Description",
                value: "Articles talking about how we like to deliver software here at CodeBuildDeploy, using the CodeBuildDeploy software as an example / POC delivery project.\n\nIncludes key areas and concepts such as Continuous Delivery, DevOps Cultures, Automation, Continuous Improvement, Software Engineering Practices and all things Software Delivery.");

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"),
                column: "Description",
                value: "Working from home is a big part of software delivery today. A HomeLab gives me a place to try out the tools and practices I use to build, deploy and run software.\n\nHere’s how I set up my network, run development environments on Proxmox and connect the lab to Azure for CodeBuildDeploy.");

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"),
                column: "Description",
                value: "An engineers workstation setup is an imperative part of their capability to deliver software effectively, comfortably and productively.\n\nThis section details the setups of the CodeBuildDeploy family. It includes articles on how to setup tools that we find useful.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"),
                column: "Description",
                value: "Articles talking about how we like to deliver software here at CodeBuildDeploy, using the CodeBuildDeploy software as an example / POC delivery project. Includes key areas and concepts such as Continuous Delivery, DevOps Cultures, Automation, Continuous Improvement, Software Engineering Practices and all things Software Delivery.");

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"),
                column: "Description",
                value: "How I run the network, Proxmox cluster, and Azure infrastructure behind the HomeLab and CodeBuildDeploy.");

            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"),
                column: "Description",
                value: "An engineers workstation setup is an imperative part of their capability to deliver software effectively, comfortably and productively. This section details the setups of the CodeBuildDeploy family. It includes articles on how to setup tools that we find useful.");
        }
    }
}

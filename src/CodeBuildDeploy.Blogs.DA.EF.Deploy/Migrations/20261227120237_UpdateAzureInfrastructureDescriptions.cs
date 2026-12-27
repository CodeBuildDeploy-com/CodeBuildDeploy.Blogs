using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAzureInfrastructureDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"),
                columns: new[] { "Description", "ShortDescription" },
                values: new object[] { "Azure subscriptions extend the HomeLab over WireGuard, with public HTTPS handled by the NanoPi. CodeBuildDeploy uses Terraform to configure its Azure environment on that shared infrastructure.", "Private Azure resources for the HomeLab" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("79a91732-fb8b-4e43-aded-1112b6ed61a9"),
                columns: new[] { "Description", "ShortDescription" },
                values: new object[] { "How I provision CodeBuildDeploy on Azure with Terraform and deploy the application to Kubernetes with Helm.", "Terraform, Azure DevOps and AKS" });
        }
    }
}

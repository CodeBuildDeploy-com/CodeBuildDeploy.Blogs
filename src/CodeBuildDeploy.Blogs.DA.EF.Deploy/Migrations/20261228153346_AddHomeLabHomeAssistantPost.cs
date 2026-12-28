using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeLabHomeAssistantPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("42eac5c9-5d16-49d4-869d-bf050cdaa0e0"), "HomeLabHomeAssistant", "How the HomeLab uses a custom Home Assistant dashboard to bring together Hue lighting, radiator controls, Aqara blinds, Zigbee sensors, Nest Protect alarms and Frigate cameras.", new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 60, "Custom dashboard and smart home devices", "Home Assistant", "homelab-home-assistant" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96"), "Philips Hue smart lighting and bridge integration", "Philips Hue" },
                    { new Guid("c378fb64-d34a-4e87-890b-70c784a1a546"), "Zigbee devices, coordinators and Zigbee2MQTT", "Zigbee" },
                    { new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae"), "Home Assistant smart home automation and dashboards", "Home Assistant" }
                });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[,]
                {
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("c378fb64-d34a-4e87-890b-70c784a1a546") },
                    { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("04e9a93b-dd12-4217-99cb-ece19c0b567f") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("a4c739d4-219a-447e-9c38-7e4be5d57f1b") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("c378fb64-d34a-4e87-890b-70c784a1a546") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"), new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("fe4df39c-4233-482d-850d-e98aabe6c14e"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("aaf6114c-a21b-4f55-980f-0754e9db8c96"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("c378fb64-d34a-4e87-890b-70c784a1a546"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("ce420bd2-3495-4c1a-bea9-0e0bce3945ae"));
        }
    }
}

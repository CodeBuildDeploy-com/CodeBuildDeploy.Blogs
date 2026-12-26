using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class AddDoraPost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("09a8afe4-d726-43f6-9878-41ca1a4d5b39"), "Dora", "Use the four DORA metrics and release batch size to spot waterfall-style handoffs and help assess whether your team is acheiving continuous delivery, shipping smaller changes safely.", new DateTime(2022, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 40, "Use DORA to ship smaller changes", "DORA", "dora" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "Tag",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7"), "DevOps Research and Assessment and software delivery metrics", "DORA" });

            migrationBuilder.InsertData(
                schema: "blg",
                table: "PostTag",
                columns: new[] { "Post_Id", "Tag_Id" },
                values: new object[] { new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"), new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "PostTag",
                keyColumns: new[] { "Post_Id", "Tag_Id" },
                keyValues: new object[] { new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"), new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7") });

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("ba35a94b-5d7b-4763-86b1-b6bb8c8104e7"));

            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Tag",
                keyColumn: "Id",
                keyValue: new Guid("af9d459c-cd32-434f-b500-fc2c0f917ef7"));
        }
    }
}

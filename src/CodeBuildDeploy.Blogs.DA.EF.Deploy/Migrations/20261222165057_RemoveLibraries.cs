using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeBuildDeploy.Blogs.DA.EF.Deploy.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLibraries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "blg",
                table: "Post",
                keyColumn: "Id",
                keyValue: new Guid("30c34d37-a663-4879-a294-e1b78431d611"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "blg",
                table: "Post",
                columns: new[] { "Id", "Author_Id", "Category_Id", "Content", "Description", "Modified", "PostedOn", "Published", "Rank", "ShortDescription", "Title", "UrlSlug" },
                values: new object[] { new Guid("30c34d37-a663-4879-a294-e1b78431d611"), new Guid("50f29cf4-ab70-4e9f-b225-4fc31ce5b4f6"), new Guid("fc3cb34b-53c9-4342-a139-9ecf6b134008"), "Libraries", "This section lists libraries I often use. These range from logging frameworks to testing tools used for testing / mocking etc.", new DateTime(2015, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2015, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 70, "Libraries you may like", "Libraries", "Libraries" });
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    /// <inheritdoc />
    public partial class update_firebase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Video",
                table: "Lessons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "file",
                table: "Lessons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Poster",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Video",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "file",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "Poster",
                table: "Courses");
        }
    }
}

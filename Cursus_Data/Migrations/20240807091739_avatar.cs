using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    /// <inheritdoc />
    public partial class avatar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                 name: "Avatar",
                 table: "Accounts",
                 type: "nvarchar(max)",
                 nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0); // 0 tương ứng với RequestStatus.Pending
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Courses");
        }

    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    public partial class ReasonReject : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Thêm cột ReasonReject nếu chưa tồn tại
            migrationBuilder.AddColumn<string>(
                name: "ReasonReject",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true); // Đặt thành true để cho phép giá trị null nếu cần

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa cột ReasonReject nếu cần hoàn tác
            migrationBuilder.DropColumn(
                name: "ReasonReject",
                table: "Courses");
        }
    }
}

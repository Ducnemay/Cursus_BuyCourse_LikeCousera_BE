using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    /// <inheritdoc />
    public partial class sua_lai_database_ordercart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_CartDetails_CartDetailId",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_CartDetailId",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "CartDetailId",
                table: "OrderDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CartDetailId",
                table: "OrderDetails",
                type: "nvarchar(50)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_CartDetailId",
                table: "OrderDetails",
                column: "CartDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_CartDetails_CartDetailId",
                table: "OrderDetails",
                column: "CartDetailId",
                principalTable: "CartDetails",
                principalColumn: "CartDetailId");
        }
    }
}

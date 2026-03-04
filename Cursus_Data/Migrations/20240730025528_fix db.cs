using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    /// <inheritdoc />
    public partial class fixdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Marks_CourseOfAccounts_StudentCourseId_StudentAccountId",
                table: "Marks");

            migrationBuilder.DropForeignKey(
                name: "FK_Responses_CourseOfAccounts_CourseId_AccountId",
                table: "Responses");

            migrationBuilder.DropIndex(
                name: "IX_Responses_CourseId_AccountId",
                table: "Responses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderDetails",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_Marks_StudentCourseId_StudentAccountId",
                table: "Marks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseOfAccounts",
                table: "CourseOfAccounts");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "StudentAccountId",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "StudentCourseId",
                table: "Marks");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "Responses",
                newName: "StudentId");

            migrationBuilder.AlterColumn<string>(
                name: "OrderDetailId",
                table: "OrderDetails",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isPayout",
                table: "OrderDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "StudentId",
                table: "Marks",
                type: "nvarchar(50)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "CourseOfAccounts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderDetails",
                table: "OrderDetails",
                column: "OrderDetailId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseOfAccounts",
                table: "CourseOfAccounts",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Responses_StudentId",
                table: "Responses",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Marks_StudentId",
                table: "Marks",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfAccounts_CourseId",
                table: "CourseOfAccounts",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Marks_CourseOfAccounts_StudentId",
                table: "Marks",
                column: "StudentId",
                principalTable: "CourseOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Responses_CourseOfAccounts_StudentId",
                table: "Responses",
                column: "StudentId",
                principalTable: "CourseOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Marks_CourseOfAccounts_StudentId",
                table: "Marks");

            migrationBuilder.DropForeignKey(
                name: "FK_Responses_CourseOfAccounts_StudentId",
                table: "Responses");

            migrationBuilder.DropIndex(
                name: "IX_Responses_StudentId",
                table: "Responses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderDetails",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_Marks_StudentId",
                table: "Marks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseOfAccounts",
                table: "CourseOfAccounts");

            migrationBuilder.DropIndex(
                name: "IX_CourseOfAccounts_CourseId",
                table: "CourseOfAccounts");

            migrationBuilder.DropColumn(
                name: "isPayout",
                table: "OrderDetails");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "Responses",
                newName: "CourseId");

            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "Responses",
                type: "nvarchar(50)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "OrderDetailId",
                table: "OrderDetails",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "StudentId",
                table: "Marks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)");

            migrationBuilder.AddColumn<string>(
                name: "StudentAccountId",
                table: "Marks",
                type: "nvarchar(50)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentCourseId",
                table: "Marks",
                type: "nvarchar(50)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "CourseOfAccounts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderDetails",
                table: "OrderDetails",
                columns: new[] { "OrderId", "CourseId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseOfAccounts",
                table: "CourseOfAccounts",
                columns: new[] { "CourseId", "AccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_Responses_CourseId_AccountId",
                table: "Responses",
                columns: new[] { "CourseId", "AccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_Marks_StudentCourseId_StudentAccountId",
                table: "Marks",
                columns: new[] { "StudentCourseId", "StudentAccountId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Marks_CourseOfAccounts_StudentCourseId_StudentAccountId",
                table: "Marks",
                columns: new[] { "StudentCourseId", "StudentAccountId" },
                principalTable: "CourseOfAccounts",
                principalColumns: new[] { "CourseId", "AccountId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Responses_CourseOfAccounts_CourseId_AccountId",
                table: "Responses",
                columns: new[] { "CourseId", "AccountId" },
                principalTable: "CourseOfAccounts",
                principalColumns: new[] { "CourseId", "AccountId" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}

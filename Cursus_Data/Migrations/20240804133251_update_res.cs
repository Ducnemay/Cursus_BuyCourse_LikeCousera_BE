using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    /// <inheritdoc />
    public partial class update_res : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QuizId",
                table: "Responses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Responses_QuizId",
                table: "Responses",
                column: "QuizId");

            migrationBuilder.AddForeignKey(
                name: "FK_Responses_Quizzes_QuizId",
                table: "Responses",
                column: "QuizId",
                principalTable: "Quizzes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Responses_Quizzes_QuizId",
                table: "Responses");

            migrationBuilder.DropIndex(
                name: "IX_Responses_QuizId",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "QuizId",
                table: "Responses");
        }
    
}
}

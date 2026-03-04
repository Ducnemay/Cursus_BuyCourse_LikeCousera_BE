using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursus_Data.Migrations
{
    /// <inheritdoc />
    public partial class fixdatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateAt",
                table: "Responses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Responses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Responses",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateAt",
                table: "Responses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateAt",
                table: "Marks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteAt",
                table: "Marks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Marks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateAt",
                table: "Marks",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateAt",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "UpdateAt",
                table: "Responses");

            migrationBuilder.DropColumn(
                name: "CreateAt",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "DeleteAt",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Marks");

            migrationBuilder.DropColumn(
                name: "UpdateAt",
                table: "Marks");
        }
    }
}

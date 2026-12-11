using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TARge25Shop.Data.Migrations
{
    /// <inheritdoc />
    public partial class addBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loan_Book_BookId1",
                table: "Loan");

            migrationBuilder.DropForeignKey(
                name: "FK_Loan_Reader_ReaderId1",
                table: "Loan");

            migrationBuilder.DropIndex(
                name: "IX_Loan_BookId1",
                table: "Loan");

            migrationBuilder.DropIndex(
                name: "IX_Loan_ReaderId1",
                table: "Loan");

            migrationBuilder.DropColumn(
                name: "BookId1",
                table: "Loan");

            migrationBuilder.DropColumn(
                name: "ReaderId1",
                table: "Loan");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReaderId",
                table: "Loan",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<Guid>(
                name: "BookId",
                table: "Loan",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Loan_BookId",
                table: "Loan",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Loan_ReaderId",
                table: "Loan",
                column: "ReaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Loan_Book_BookId",
                table: "Loan",
                column: "BookId",
                principalTable: "Book",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Loan_Reader_ReaderId",
                table: "Loan",
                column: "ReaderId",
                principalTable: "Reader",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loan_Book_BookId",
                table: "Loan");

            migrationBuilder.DropForeignKey(
                name: "FK_Loan_Reader_ReaderId",
                table: "Loan");

            migrationBuilder.DropIndex(
                name: "IX_Loan_BookId",
                table: "Loan");

            migrationBuilder.DropIndex(
                name: "IX_Loan_ReaderId",
                table: "Loan");

            migrationBuilder.AlterColumn<string>(
                name: "ReaderId",
                table: "Loan",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "BookId",
                table: "Loan",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "BookId1",
                table: "Loan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReaderId1",
                table: "Loan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loan_BookId1",
                table: "Loan",
                column: "BookId1");

            migrationBuilder.CreateIndex(
                name: "IX_Loan_ReaderId1",
                table: "Loan",
                column: "ReaderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Loan_Book_BookId1",
                table: "Loan",
                column: "BookId1",
                principalTable: "Book",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Loan_Reader_ReaderId1",
                table: "Loan",
                column: "ReaderId1",
                principalTable: "Reader",
                principalColumn: "Id");
        }
    }
}

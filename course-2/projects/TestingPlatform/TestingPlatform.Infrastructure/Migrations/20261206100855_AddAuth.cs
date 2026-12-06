using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestingPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestResult_Attempts_AttemptId",
                table: "TestResult");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResult_Students_StudentId",
                table: "TestResult");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResult_Tests_TestId",
                table: "TestResult");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestResult",
                table: "TestResult");

            migrationBuilder.RenameTable(
                name: "TestResult",
                newName: "TestResults");

            migrationBuilder.RenameIndex(
                name: "IX_TestResult_TestId_AttemptId_StudentId",
                table: "TestResults",
                newName: "IX_TestResults_TestId_AttemptId_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_TestResult_StudentId",
                table: "TestResults",
                newName: "IX_TestResults_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_TestResult_AttemptId",
                table: "TestResults",
                newName: "IX_TestResults_AttemptId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestResults",
                table: "TestResults",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_Attempts_AttemptId",
                table: "TestResults",
                column: "AttemptId",
                principalTable: "Attempts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_Students_StudentId",
                table: "TestResults",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_Tests_TestId",
                table: "TestResults",
                column: "TestId",
                principalTable: "Tests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_Attempts_AttemptId",
                table: "TestResults");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_Students_StudentId",
                table: "TestResults");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_Tests_TestId",
                table: "TestResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestResults",
                table: "TestResults");

            migrationBuilder.RenameTable(
                name: "TestResults",
                newName: "TestResult");

            migrationBuilder.RenameIndex(
                name: "IX_TestResults_TestId_AttemptId_StudentId",
                table: "TestResult",
                newName: "IX_TestResult_TestId_AttemptId_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_TestResults_StudentId",
                table: "TestResult",
                newName: "IX_TestResult_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_TestResults_AttemptId",
                table: "TestResult",
                newName: "IX_TestResult_AttemptId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestResult",
                table: "TestResult",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TestResult_Attempts_AttemptId",
                table: "TestResult",
                column: "AttemptId",
                principalTable: "Attempts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResult_Students_StudentId",
                table: "TestResult",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResult_Tests_TestId",
                table: "TestResult",
                column: "TestId",
                principalTable: "Tests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

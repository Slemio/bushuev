using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestingPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Attempt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attempt_Students_StudentId",
                table: "Attempt");

            migrationBuilder.DropForeignKey(
                name: "FK_Attempt_Tests_TestId",
                table: "Attempt");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResult_Attempt_AttemptId",
                table: "TestResult");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAttemptAnswer_Attempt_AttemptId",
                table: "UserAttemptAnswer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Attempt",
                table: "Attempt");

            migrationBuilder.RenameTable(
                name: "Attempt",
                newName: "Attempts");

            migrationBuilder.RenameIndex(
                name: "IX_Attempt_TestId",
                table: "Attempts",
                newName: "IX_Attempts_TestId");

            migrationBuilder.RenameIndex(
                name: "IX_Attempt_StudentId",
                table: "Attempts",
                newName: "IX_Attempts_StudentId");

            migrationBuilder.AlterColumn<int>(
                name: "MaxAttempts",
                table: "Tests",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "DurationMinutes",
                table: "Tests",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SubmittedAt",
                table: "Attempts",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Attempts",
                table: "Attempts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attempts_Students_StudentId",
                table: "Attempts",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Attempts_Tests_TestId",
                table: "Attempts",
                column: "TestId",
                principalTable: "Tests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResult_Attempts_AttemptId",
                table: "TestResult",
                column: "AttemptId",
                principalTable: "Attempts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAttemptAnswer_Attempts_AttemptId",
                table: "UserAttemptAnswer",
                column: "AttemptId",
                principalTable: "Attempts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attempts_Students_StudentId",
                table: "Attempts");

            migrationBuilder.DropForeignKey(
                name: "FK_Attempts_Tests_TestId",
                table: "Attempts");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResult_Attempts_AttemptId",
                table: "TestResult");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAttemptAnswer_Attempts_AttemptId",
                table: "UserAttemptAnswer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Attempts",
                table: "Attempts");

            migrationBuilder.RenameTable(
                name: "Attempts",
                newName: "Attempt");

            migrationBuilder.RenameIndex(
                name: "IX_Attempts_TestId",
                table: "Attempt",
                newName: "IX_Attempt_TestId");

            migrationBuilder.RenameIndex(
                name: "IX_Attempts_StudentId",
                table: "Attempt",
                newName: "IX_Attempt_StudentId");

            migrationBuilder.AlterColumn<int>(
                name: "MaxAttempts",
                table: "Tests",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DurationMinutes",
                table: "Tests",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "SubmittedAt",
                table: "Attempt",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Attempt",
                table: "Attempt",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attempt_Students_StudentId",
                table: "Attempt",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Attempt_Tests_TestId",
                table: "Attempt",
                column: "TestId",
                principalTable: "Tests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResult_Attempt_AttemptId",
                table: "TestResult",
                column: "AttemptId",
                principalTable: "Attempt",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAttemptAnswer_Attempt_AttemptId",
                table: "UserAttemptAnswer",
                column: "AttemptId",
                principalTable: "Attempt",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMed.Application.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsToIAMedicalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Engine",
                table: "IA_SimulationRuns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VersionTag",
                table: "IA_SimulationRuns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmbeddingVector",
                table: "IA_MedicalCases",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "Engine",
                table: "IA_MedicalCases",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Prompt",
                table: "IA_MedicalCases",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReponseIA",
                table: "IA_MedicalCases",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "Timestamp",
                table: "IA_MedicalCases",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "DurationMs",
                table: "IA_Benchmarks",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "TokensUsed",
                table: "IA_Benchmarks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Engine",
                table: "IA_AuditLogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Prompt",
                table: "IA_AuditLogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RawResponse",
                table: "IA_AuditLogs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Engine",
                table: "IA_SimulationRuns");

            migrationBuilder.DropColumn(
                name: "VersionTag",
                table: "IA_SimulationRuns");

            migrationBuilder.DropColumn(
                name: "EmbeddingVector",
                table: "IA_MedicalCases");

            migrationBuilder.DropColumn(
                name: "Engine",
                table: "IA_MedicalCases");

            migrationBuilder.DropColumn(
                name: "Prompt",
                table: "IA_MedicalCases");

            migrationBuilder.DropColumn(
                name: "ReponseIA",
                table: "IA_MedicalCases");

            migrationBuilder.DropColumn(
                name: "Timestamp",
                table: "IA_MedicalCases");

            migrationBuilder.DropColumn(
                name: "DurationMs",
                table: "IA_Benchmarks");

            migrationBuilder.DropColumn(
                name: "TokensUsed",
                table: "IA_Benchmarks");

            migrationBuilder.DropColumn(
                name: "Engine",
                table: "IA_AuditLogs");

            migrationBuilder.DropColumn(
                name: "Prompt",
                table: "IA_AuditLogs");

            migrationBuilder.DropColumn(
                name: "RawResponse",
                table: "IA_AuditLogs");
        }
    }
}

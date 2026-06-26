using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMed.Infrastructure.Migrations
{
    public partial class AddArchiveFieldsToGeneralPatientBilan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "General_Patient_Bilan",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "General_Patient_Bilan",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "General_Patient_Bilan",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAtUtc",
                table: "General_Patient_Bilan",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "IsArchived", table: "General_Patient_Bilan");
            migrationBuilder.DropColumn(name: "CreatedAtUtc", table: "General_Patient_Bilan");
            migrationBuilder.DropColumn(name: "UpdatedAtUtc", table: "General_Patient_Bilan");
            migrationBuilder.DropColumn(name: "ArchivedAtUtc", table: "General_Patient_Bilan");
        }
    }
}

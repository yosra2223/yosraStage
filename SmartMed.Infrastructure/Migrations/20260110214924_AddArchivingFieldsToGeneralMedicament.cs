using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMed.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddArchivingFieldsToGeneralMedicament : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "General_Medicaments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "General_Medicaments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Id_User_Created",
                table: "General_Medicaments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "General_Medicaments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "General_Medicaments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "General_Medicaments");

            migrationBuilder.DropColumn(
                name: "Id_User_Created",
                table: "General_Medicaments");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "General_Medicaments");
        }
    }
}

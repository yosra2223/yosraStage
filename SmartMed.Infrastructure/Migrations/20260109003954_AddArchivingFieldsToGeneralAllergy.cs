using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMed.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddArchivingFieldsToGeneralAllergy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "General_Allergy",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "General_Allergy",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "General_Allergy");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "General_Allergy");
        }
    }
}

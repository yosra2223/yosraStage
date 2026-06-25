using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMed.Infrastructure.Identity.Migrations
{
    /// <inheritdoc />
    public partial class AddLockoutEndColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LockoutEnd",
                table: "General_User",
                type: "datetimeoffset",
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

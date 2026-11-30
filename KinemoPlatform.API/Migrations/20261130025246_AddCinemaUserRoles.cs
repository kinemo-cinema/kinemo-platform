using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KinemoPlatform.API.Migrations
{
    public partial class AddCinemaUserRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "iam_users",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Technician");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "role",
                table: "iam_users");
        }
    }
}

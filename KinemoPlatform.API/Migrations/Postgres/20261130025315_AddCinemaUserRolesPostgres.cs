using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KinemoPlatform.API.Migrations.Postgres
{
    public partial class AddCinemaUserRolesPostgres : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "iam_users",
                type: "character varying(20)",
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

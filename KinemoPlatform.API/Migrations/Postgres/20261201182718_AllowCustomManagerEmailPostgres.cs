using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KinemoPlatform.API.Migrations.Postgres
{
    public partial class AllowCustomManagerEmailPostgres : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_iam_single_manager",
                table: "iam_users");

            migrationBuilder.AddColumn<int>(
                name: "manager_slot",
                table: "iam_users",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE iam_users SET manager_slot = 1 WHERE role = 'Manager';");

            migrationBuilder.CreateIndex(
                name: "i_x_iam_users_manager_slot",
                table: "iam_users",
                column: "manager_slot",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_iam_manager_slot",
                table: "iam_users",
                sql: "(role = 'Manager' AND manager_slot IS NOT NULL AND manager_slot = 1) OR (role <> 'Manager' AND manager_slot IS NULL)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "ck_iam_single_manager",
                table: "iam_users",
                sql: "role <> 'Manager' OR normalized_username = 'GERENTE@GMAIL.COM'");

            migrationBuilder.DropIndex(
                name: "i_x_iam_users_manager_slot",
                table: "iam_users");

            migrationBuilder.DropCheckConstraint(
                name: "ck_iam_manager_slot",
                table: "iam_users");

            migrationBuilder.DropColumn(
                name: "manager_slot",
                table: "iam_users");
        }
    }
}
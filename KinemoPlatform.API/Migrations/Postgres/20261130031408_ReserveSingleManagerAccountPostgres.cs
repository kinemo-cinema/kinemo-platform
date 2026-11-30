using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KinemoPlatform.API.Migrations.Postgres
{
    public partial class ReserveSingleManagerAccountPostgres : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "password_setup_expires_at",
                table: "iam_users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "password_setup_hash",
                table: "iam_users",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_iam_single_manager",
                table: "iam_users",
                sql: "role <> 'Manager' OR normalized_username = 'GERENTE@GMAIL.COM'");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_iam_single_manager",
                table: "iam_users");

            migrationBuilder.DropColumn(
                name: "password_setup_expires_at",
                table: "iam_users");

            migrationBuilder.DropColumn(
                name: "password_setup_hash",
                table: "iam_users");
        }
    }
}

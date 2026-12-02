using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KinemoPlatform.API.Migrations.Postgres
{
    public partial class AddCinemaRegistryPostgres : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cinemas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_cinemas", x => x.id);
                });

            migrationBuilder.Sql(
                "INSERT INTO cinemas (id, name) SELECT DISTINCT cinema_id, CONCAT('Cinema #', cinema_id) FROM subscriptions;");

            migrationBuilder.Sql(
                "SELECT setval(pg_get_serial_sequence('cinemas', 'id'), COALESCE((SELECT MAX(id) FROM cinemas), 1), EXISTS(SELECT 1 FROM cinemas));");

            migrationBuilder.CreateIndex(
                name: "i_x_subscriptions_cinema_id",
                table: "subscriptions",
                column: "cinema_id");

            migrationBuilder.CreateIndex(
                name: "i_x_cinemas_name",
                table: "cinemas",
                column: "name");

            migrationBuilder.AddForeignKey(
                name: "f_k_subscriptions_cinemas_cinema_id",
                table: "subscriptions",
                column: "cinema_id",
                principalTable: "cinemas",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "f_k_subscriptions_cinemas_cinema_id",
                table: "subscriptions");

            migrationBuilder.DropTable(
                name: "cinemas");

            migrationBuilder.DropIndex(
                name: "i_x_subscriptions_cinema_id",
                table: "subscriptions");
        }
    }
}
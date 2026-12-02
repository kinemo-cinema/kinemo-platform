using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace KinemoPlatform.API.Migrations
{
    public partial class AddCinemaRegistry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cinemas",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_cinemas", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.Sql(
                "INSERT INTO cinemas (id, name) SELECT DISTINCT cinema_id, CONCAT('Cinema #', cinema_id) FROM subscriptions;");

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
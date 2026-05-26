using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECISportCenter.Migrations
{
    public partial class AddMetodoPagoReserva : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetodoPago",
                table: "Reservas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetodoPago",
                table: "Reservas");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusteriKayitSistemi.Migrations
{
    /// <inheritdoc />
    public partial class KampanyaTablosuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kampanyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KampanyaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IndirimOrani = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kampanyalar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kampanyalar");
        }
    }
}

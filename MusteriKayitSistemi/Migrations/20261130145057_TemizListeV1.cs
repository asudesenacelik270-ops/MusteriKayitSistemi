using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusteriKayitSistemi.Migrations
{
    /// <inheritdoc />
    public partial class TemizListeV1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kampanyalar");

            migrationBuilder.DropTable(
                name: "Salonlar");

            migrationBuilder.DropTable(
                name: "Yorumlar");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Odemeler",
                table: "Odemeler");

            migrationBuilder.RenameTable(
                name: "Odemeler",
                newName: "Odeme");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Odeme",
                table: "Odeme",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Odeme",
                table: "Odeme");

            migrationBuilder.RenameTable(
                name: "Odeme",
                newName: "Odemeler");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Odemeler",
                table: "Odemeler",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Kampanyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GecerliMi = table.Column<bool>(type: "bit", nullable: false),
                    IndirimKodu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IndirimOrani = table.Column<int>(type: "int", nullable: false),
                    KampanyaAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kampanyalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Salonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false),
                    SalonAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sehir = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salonlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Yorumlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilmId = table.Column<int>(type: "int", nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    Puan = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yorumlar", x => x.Id);
                });
        }
    }
}

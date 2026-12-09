using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusteriKayitSistemi.Migrations
{
    /// <inheritdoc />
    public partial class BiletMusteriIdDuzenleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MusteriId",
                table: "Biletler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Biletler_MusteriId",
                table: "Biletler",
                column: "MusteriId");

            migrationBuilder.AddForeignKey(
                name: "FK_Biletler_Musteriler_MusteriId",
                table: "Biletler",
                column: "MusteriId",
                principalTable: "Musteriler",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Biletler_Musteriler_MusteriId",
                table: "Biletler");

            migrationBuilder.DropIndex(
                name: "IX_Biletler_MusteriId",
                table: "Biletler");

            migrationBuilder.DropColumn(
                name: "MusteriId",
                table: "Biletler");
        }
    }
}

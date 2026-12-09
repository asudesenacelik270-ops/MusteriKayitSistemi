using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusteriKayitSistemi.Migrations
{
    /// <inheritdoc />
    public partial class FilmAlanlariGuncellendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fiyat",
                table: "Filmler");

            migrationBuilder.AlterColumn<int>(
                name: "SureDakika",
                table: "Filmler",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "FilmAdi",
                table: "Filmler",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Filmler",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EklenmeTarihi",
                table: "Filmler",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<double>(
                name: "Puan",
                table: "Filmler",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YayinYili",
                table: "Filmler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Yonetmen",
                table: "Filmler",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EklenmeTarihi",
                table: "Filmler");

            migrationBuilder.DropColumn(
                name: "Puan",
                table: "Filmler");

            migrationBuilder.DropColumn(
                name: "YayinYili",
                table: "Filmler");

            migrationBuilder.DropColumn(
                name: "Yonetmen",
                table: "Filmler");

            migrationBuilder.AlterColumn<int>(
                name: "SureDakika",
                table: "Filmler",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FilmAdi",
                table: "Filmler",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Filmler",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Fiyat",
                table: "Filmler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vardiyatakipotomasyonu.Migrations
{
    /// <inheritdoc />
    public partial class AddIzinTalepleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaslangicTarihi",
                table: "Vardiyalar");

            migrationBuilder.RenameColumn(
                name: "BitisTarihi",
                table: "Vardiyalar",
                newName: "Tarih");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "BaslangicSaat",
                table: "Vardiyalar",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "BitisSaat",
                table: "Vardiyalar",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Vardiyalar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "IzinTalepleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IzinTuru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IzinTalepleri", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IzinTalepleri");

            migrationBuilder.DropColumn(
                name: "BaslangicSaat",
                table: "Vardiyalar");

            migrationBuilder.DropColumn(
                name: "BitisSaat",
                table: "Vardiyalar");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Vardiyalar");

            migrationBuilder.RenameColumn(
                name: "Tarih",
                table: "Vardiyalar",
                newName: "BitisTarihi");

            migrationBuilder.AddColumn<DateTime>(
                name: "BaslangicTarihi",
                table: "Vardiyalar",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}

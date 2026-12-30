using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StokTakipSistemi.Migrations
{
    /// <inheritdoc />
    public partial class UretilenSistemVeKarAnalizi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UretilenSistemler",
                columns: table => new
                {
                    UretilenSistemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SistemAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UretimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ParaBirimi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ToplamMaliyet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    ParcalarIadeEdildi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UretilenSistemler", x => x.UretilenSistemID);
                });

            migrationBuilder.CreateTable(
                name: "UretilenSistemLoglari",
                columns: table => new
                {
                    LogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UretilenSistemID = table.Column<int>(type: "int", nullable: false),
                    Aksiyon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UretilenSistemLoglari", x => x.LogID);
                    table.ForeignKey(
                        name: "FK_UretilenSistemLoglari_UretilenSistemler_UretilenSistemID",
                        column: x => x.UretilenSistemID,
                        principalTable: "UretilenSistemler",
                        principalColumn: "UretilenSistemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UretilenSistemParcalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UretilenSistemID = table.Column<int>(type: "int", nullable: false),
                    ParcaID = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    BirimMaliyet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SatirToplami = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UretilenSistemParcalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UretilenSistemParcalar_Parcalar_ParcaID",
                        column: x => x.ParcaID,
                        principalTable: "Parcalar",
                        principalColumn: "ParcaID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UretilenSistemParcalar_UretilenSistemler_UretilenSistemID",
                        column: x => x.UretilenSistemID,
                        principalTable: "UretilenSistemler",
                        principalColumn: "UretilenSistemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UretilenSistemLoglari_UretilenSistemID",
                table: "UretilenSistemLoglari",
                column: "UretilenSistemID");

            migrationBuilder.CreateIndex(
                name: "IX_UretilenSistemParcalar_ParcaID",
                table: "UretilenSistemParcalar",
                column: "ParcaID");

            migrationBuilder.CreateIndex(
                name: "IX_UretilenSistemParcalar_UretilenSistemID",
                table: "UretilenSistemParcalar",
                column: "UretilenSistemID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UretilenSistemLoglari");

            migrationBuilder.DropTable(
                name: "UretilenSistemParcalar");

            migrationBuilder.DropTable(
                name: "UretilenSistemler");
        }
    }
}

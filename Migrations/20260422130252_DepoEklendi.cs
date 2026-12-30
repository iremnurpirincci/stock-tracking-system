using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StokTakipSistemi.Migrations
{
    /// <inheritdoc />
    public partial class DepoEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepoId",
                table: "Parcalar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Depolar",
                columns: table => new
                {
                    DepoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepoAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SorumluKisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Depolar", x => x.DepoId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Parcalar_DepoId",
                table: "Parcalar",
                column: "DepoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parcalar_Depolar_DepoId",
                table: "Parcalar",
                column: "DepoId",
                principalTable: "Depolar",
                principalColumn: "DepoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parcalar_Depolar_DepoId",
                table: "Parcalar");

            migrationBuilder.DropTable(
                name: "Depolar");

            migrationBuilder.DropIndex(
                name: "IX_Parcalar_DepoId",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "DepoId",
                table: "Parcalar");
        }
    }
}

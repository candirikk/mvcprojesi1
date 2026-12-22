using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace mvcprojesi1.Migrations
{
    /// <inheritdoc />
    public partial class YardimciTablolarEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServisDurumuId",
                table: "IsEmirleri",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ServisKategorisiId",
                table: "IsEmirleri",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ServisDurumlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DurumAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisDurumlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServisKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisKategorileri", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ServisDurumlari",
                columns: new[] { "Id", "AktifMi", "DurumAdi" },
                values: new object[,]
                {
                    { 1, true, "Beklemede" },
                    { 2, true, "İşlemde" },
                    { 3, true, "Parça Bekleniyor" },
                    { 4, true, "Tamamlandı" }
                });

            migrationBuilder.InsertData(
                table: "ServisKategorileri",
                columns: new[] { "Id", "AktifMi", "KategoriAdi" },
                values: new object[,]
                {
                    { 1, true, "Periyodik Bakım" },
                    { 2, true, "Motor ve Mekanik" },
                    { 3, true, "Elektrik ve Elektronik" },
                    { 4, true, "Kaporta ve Boya" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_ServisDurumuId",
                table: "IsEmirleri",
                column: "ServisDurumuId");

            migrationBuilder.CreateIndex(
                name: "IX_IsEmirleri_ServisKategorisiId",
                table: "IsEmirleri",
                column: "ServisKategorisiId");

            migrationBuilder.AddForeignKey(
                name: "FK_IsEmirleri_ServisDurumlari_ServisDurumuId",
                table: "IsEmirleri",
                column: "ServisDurumuId",
                principalTable: "ServisDurumlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IsEmirleri_ServisKategorileri_ServisKategorisiId",
                table: "IsEmirleri",
                column: "ServisKategorisiId",
                principalTable: "ServisKategorileri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IsEmirleri_ServisDurumlari_ServisDurumuId",
                table: "IsEmirleri");

            migrationBuilder.DropForeignKey(
                name: "FK_IsEmirleri_ServisKategorileri_ServisKategorisiId",
                table: "IsEmirleri");

            migrationBuilder.DropTable(
                name: "ServisDurumlari");

            migrationBuilder.DropTable(
                name: "ServisKategorileri");

            migrationBuilder.DropIndex(
                name: "IX_IsEmirleri_ServisDurumuId",
                table: "IsEmirleri");

            migrationBuilder.DropIndex(
                name: "IX_IsEmirleri_ServisKategorisiId",
                table: "IsEmirleri");

            migrationBuilder.DropColumn(
                name: "ServisDurumuId",
                table: "IsEmirleri");

            migrationBuilder.DropColumn(
                name: "ServisKategorisiId",
                table: "IsEmirleri");
        }
    }
}

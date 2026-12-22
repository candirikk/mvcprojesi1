using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvcprojesi1.Migrations
{
    /// <inheritdoc />
    public partial class DekontVeKullaniciFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DekontYolu",
                table: "IsEmirleri",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KullaniciId",
                table: "IsEmirleri",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DekontYolu",
                table: "IsEmirleri");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "IsEmirleri");
        }
    }
}

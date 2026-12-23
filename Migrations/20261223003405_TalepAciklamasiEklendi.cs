using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mvcprojesi1.Migrations
{
    /// <inheritdoc />
    public partial class TalepAciklamasiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TalepAciklamasi",
                table: "IsEmirleri",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TalepAciklamasi",
                table: "IsEmirleri");
        }
    }
}

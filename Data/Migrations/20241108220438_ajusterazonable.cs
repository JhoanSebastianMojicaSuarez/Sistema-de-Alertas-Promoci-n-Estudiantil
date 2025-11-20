using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppUdies.Migrations
{
    /// <inheritdoc />
    public partial class ajusterazonable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AjusteRazonable",
                table: "Rendimientos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DescripcionAjusteRazonable",
                table: "Rendimientos",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AjusteRazonable",
                table: "Rendimientos");

            migrationBuilder.DropColumn(
                name: "DescripcionAjusteRazonable",
                table: "Rendimientos");
        }
    }
}

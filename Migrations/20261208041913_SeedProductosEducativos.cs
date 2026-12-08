using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ErpUnicah.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductosEducativos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Codigo", "Exento", "Existencia", "ExistenciaMinima", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, "LIB-ESP-01", false, 12, 5, "Libro de Español 1", 350m },
                    { 2, "LIB-MAT-01", false, 4, 5, "Cuaderno de Matematicas", 175m },
                    { 3, "CAL-CIE-01", false, 8, 3, "Calculadora Cientifica", 450m },
                    { 4, "JUG-CIE-01", false, 2, 4, "Kit de Experimentos Cientificos", 890m },
                    { 5, "ART-ESC-01", true, 20, 6, "Set de Lapices de Colores", 225m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ErpUnicah.Migrations
{
    /// <inheritdoc />
    public partial class SeedClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Activo", "Correo", "Direccion", "Edad", "Nombre", "Sexo", "Telefono" },
                values: new object[,]
                {
                    { 6, true, "ana.martinez@ejemplo.com", "Colonia Centro, Tegucigalpa", 28, "Ana Martinez", "Femenino", "9999-1001" },
                    { 7, true, "carlos.rodriguez@ejemplo.com", "Barrio Abajo, San Pedro Sula", 35, "Carlos Rodriguez", "Masculino", "9999-1002" },
                    { 8, true, "maria.lopez@ejemplo.com", "Residencial El Bosque, Comayagua", 42, "Maria Lopez", "Femenino", "9999-1003" },
                    { 9, false, "jose.hernandez@ejemplo.com", "Barrio El Centro, La Ceiba", 31, "Jose Hernandez", "Masculino", "9999-1004" },
                    { 10, true, "sofia.castro@ejemplo.com", "Colonia Las Flores, Choluteca", 24, "Sofia Castro", "Femenino", "9999-1005" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Clientes",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}

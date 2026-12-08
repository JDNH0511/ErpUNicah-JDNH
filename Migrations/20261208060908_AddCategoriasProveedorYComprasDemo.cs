using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ErpUnicah.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoriasProveedorYComprasDemo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasProveedor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Activa = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasProveedor", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CategoriasProveedor",
                columns: new[] { "Id", "Activa", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Papeleria" },
                    { 2, true, "Tecnologia" },
                    { 3, true, "Mobiliario" },
                    { 4, true, "Libros" },
                    { 5, true, "Material didactico" }
                });

            migrationBuilder.AddColumn<int>(
                name: "CategoriaProveedorId",
                table: "Proveedores",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.Sql(
                "INSERT INTO \"CategoriasProveedor\" (\"Nombre\", \"Activa\") " +
                "SELECT DISTINCT CASE WHEN trim(p.\"Categoria\") = '' THEN 'Sin categoria' ELSE trim(p.\"Categoria\") END, 1 " +
                "FROM \"Proveedores\" AS p " +
                "WHERE NOT EXISTS (" +
                "SELECT 1 FROM \"CategoriasProveedor\" AS c " +
                "WHERE c.\"Nombre\" = CASE WHEN trim(p.\"Categoria\") = '' THEN 'Sin categoria' ELSE trim(p.\"Categoria\") END)");

            migrationBuilder.Sql(
                "UPDATE \"Proveedores\" SET \"CategoriaProveedorId\" = (" +
                "SELECT c.\"Id\" FROM \"CategoriasProveedor\" AS c " +
                "WHERE c.\"Nombre\" = CASE WHEN trim(\"Proveedores\".\"Categoria\") = '' THEN 'Sin categoria' ELSE trim(\"Proveedores\".\"Categoria\") END " +
                "LIMIT 1)");

            migrationBuilder.InsertData(
                table: "Compras",
                columns: new[] { "Id", "Estado", "Fecha", "FechaRecepcion", "Impuestos", "NumeroDocumento", "Observaciones", "ProveedorId", "Subtotal", "Total" },
                values: new object[,]
                {
                    { 1, "Pendiente", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 450m, "DEMO-COMP-001", "Compra de demostracion. Pendiente de recepcion.", 1, 4800m, 5250m },
                    { 2, "Pendiente", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 114m, "DEMO-COMP-002", "Compra de demostracion. Pendiente de recepcion.", 2, 760m, 874m },
                    { 3, "Pendiente", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 315m, "DEMO-COMP-003", "Compra de demostracion. Pendiente de recepcion.", 3, 2100m, 2415m }
                });

            migrationBuilder.InsertData(
                table: "CompraDetalles",
                columns: new[] { "Id", "Cantidad", "CompraId", "CostoUnitario", "Impuesto", "NombreImpuesto", "ProductoId", "Subtotal", "TasaImpuesto", "Total" },
                values: new object[,]
                {
                    { 1, 10, 1, 300m, 450m, "ISV general", 1, 3000m, 15m, 3450m },
                    { 2, 12, 1, 150m, 0m, "Exento", 5, 1800m, 0m, 1800m },
                    { 3, 2, 2, 380m, 114m, "ISV general", 3, 760m, 15m, 874m },
                    { 4, 3, 3, 700m, 315m, "ISV general", 4, 2100m, 15m, 2415m }
                });

            migrationBuilder.DropColumn(
                name: "Categoria",
                table: "Proveedores");

            migrationBuilder.AlterColumn<int>(
                name: "CategoriaProveedorId",
                table: "Proveedores",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_CategoriaProveedorId",
                table: "Proveedores",
                column: "CategoriaProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasProveedor_Nombre",
                table: "CategoriasProveedor",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Proveedores_CategoriasProveedor_CategoriaProveedorId",
                table: "Proveedores",
                column: "CategoriaProveedorId",
                principalTable: "CategoriasProveedor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CompraDetalles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CompraDetalles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CompraDetalles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CompraDetalles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropForeignKey(
                name: "FK_Proveedores_CategoriasProveedor_CategoriaProveedorId",
                table: "Proveedores");

            migrationBuilder.AddColumn<string>(
                name: "Categoria",
                table: "Proveedores",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE \"Proveedores\" SET \"Categoria\" = (" +
                "SELECT c.\"Nombre\" FROM \"CategoriasProveedor\" AS c " +
                "WHERE c.\"Id\" = \"Proveedores\".\"CategoriaProveedorId\" LIMIT 1)");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_CategoriaProveedorId",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "CategoriaProveedorId",
                table: "Proveedores");

            migrationBuilder.AlterColumn<string>(
                name: "Categoria",
                table: "Proveedores",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.DropIndex(
                name: "IX_CategoriasProveedor_Nombre",
                table: "CategoriasProveedor");

            migrationBuilder.DropTable(
                name: "CategoriasProveedor");
        }
    }
}

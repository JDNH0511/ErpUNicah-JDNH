using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ErpUnicah.Migrations
{
    /// <inheritdoc />
    public partial class SeedProveedoresYEmpleados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Empleados",
                columns: new[] { "Id", "Correo", "Direccion", "Estado", "FechaNacimiento", "Fotografia", "Identidad", "Nombre", "Sexo", "Telefono" },
                values: new object[,]
                {
                    { 1, "laura.mejia@empleados.example", "Tegucigalpa", "Activo", new DateTime(1990, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "08011990123451", "Laura Mejia", "Femenino", "9999-2001" },
                    { 2, "daniel.flores@empleados.example", "San Pedro Sula", "Activo", new DateTime(1985, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "08011985123452", "Daniel Flores", "Masculino", "9999-2002" },
                    { 3, "karla.pineda@empleados.example", "Comayagua", "Activo", new DateTime(1995, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "08011995123453", "Karla Pineda", "Femenino", "9999-2003" },
                    { 4, "mario.cruz@empleados.example", "La Ceiba", "Inactivo", new DateTime(1988, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "08011988123454", "Mario Cruz", "Masculino", "9999-2004" },
                    { 5, "sofia.reyes@empleados.example", "Choluteca", "Activo", new DateTime(2000, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "08012000123455", "Sofia Reyes", "Femenino", "9999-2005" }
                });

            migrationBuilder.InsertData(
                table: "Proveedores",
                columns: new[] { "Id", "Categoria", "CorreoElectronico", "Direccion", "Estado", "Nombre", "RTN", "SitioWeb", "Telefono" },
                values: new object[,]
                {
                    { 1, "Papeleria", "ventas@papeleria-demo.example", "Tegucigalpa", "Activo", "Papeleria Escolar Demo", "08011999123451", "https://papeleria-demo.example", "2234-1001" },
                    { 2, "Tecnologia", "contacto@tecnologia-demo.example", "San Pedro Sula", "Activo", "Tecnologia Educativa Demo", "08011999123452", "https://tecnologia-demo.example", "2234-1002" },
                    { 3, "Mobiliario", "info@mobiliario-demo.example", "Comayagua", "Activo", "Mobiliario Aula Demo", "08011999123453", null, "2234-1003" },
                    { 4, "Libros", "pedidos@editorial-demo.example", "La Ceiba", "Inactivo", "Editorial Aprender Demo", "08011999123454", "https://editorial-demo.example", "2234-1004" },
                    { 5, "Material didactico", "ventas@didactico-demo.example", "Choluteca", "Suspendido", "Material Didactico Demo", "08011999123455", null, "2234-1005" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Empleados",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}

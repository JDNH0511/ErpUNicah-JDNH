using ErpUnicah.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Data;

public class ErpContext : IdentityDbContext<ApplicationUser>
{
    public ErpContext(DbContextOptions<ErpContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<VentaDetalle> VentaDetalles => Set<VentaDetalle>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Impuesto> Impuestos => Set<Impuesto>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<CompraDetalle> CompraDetalles => Set<CompraDetalle>();
    public DbSet<CategoriaProveedor> CategoriasProveedor => Set<CategoriaProveedor>();
    public DbSet<Moneda> Monedas => Set<Moneda>();
    public DbSet<MetodoPago> MetodosPago => Set<MetodoPago>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<InventarioSucursal> InventariosPorSucursal => Set<InventarioSucursal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .Property(user => user.NombreCompleto)
            .HasMaxLength(120)
            .IsRequired();

        modelBuilder.Entity<Producto>()
            .HasIndex(producto => producto.Codigo)
            .IsUnique();

        modelBuilder.Entity<Proveedor>()
            .HasIndex(proveedor => proveedor.RTN)
            .IsUnique();

        modelBuilder.Entity<CategoriaProveedor>()
            .HasIndex(categoria => categoria.Nombre)
            .IsUnique();

        modelBuilder.Entity<Moneda>()
            .HasIndex(moneda => moneda.Codigo)
            .IsUnique();

        modelBuilder.Entity<Moneda>()
            .Property(moneda => moneda.TasaCambioHnl)
            .HasPrecision(18, 6);

        modelBuilder.Entity<MetodoPago>()
            .HasIndex(metodo => metodo.Nombre)
            .IsUnique();

        modelBuilder.Entity<Sucursal>()
            .HasIndex(sucursal => sucursal.Nombre)
            .IsUnique();

        modelBuilder.Entity<InventarioSucursal>()
            .HasIndex(inventario => new { inventario.ProductoId, inventario.SucursalId })
            .IsUnique();

        modelBuilder.Entity<InventarioSucursal>()
            .HasOne(inventario => inventario.Producto)
            .WithMany(producto => producto.InventariosPorSucursal)
            .HasForeignKey(inventario => inventario.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InventarioSucursal>()
            .HasOne(inventario => inventario.Sucursal)
            .WithMany()
            .HasForeignKey(inventario => inventario.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Proveedor>()
            .HasOne(proveedor => proveedor.CategoriaProveedor)
            .WithMany()
            .HasForeignKey(proveedor => proveedor.CategoriaProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Empleado>()
            .HasIndex(empleado => empleado.Identidad)
            .IsUnique();

        modelBuilder.Entity<Producto>()
            .Property(producto => producto.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Impuesto>()
            .Property(impuesto => impuesto.Tasa)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Impuesto>()
            .HasIndex(impuesto => impuesto.Nombre)
            .IsUnique();

        modelBuilder.Entity<Producto>()
            .HasOne(producto => producto.Impuesto)
            .WithMany()
            .HasForeignKey(producto => producto.ImpuestoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .Property(venta => venta.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Venta>()
            .Property(venta => venta.Isv)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Venta>()
            .Property(venta => venta.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Venta>()
            .Property(venta => venta.TasaCambio)
            .HasPrecision(18, 6);

        modelBuilder.Entity<Venta>()
            .HasIndex(venta => venta.NumeroFactura)
            .IsUnique();

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.Cliente)
            .WithMany()
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.Moneda)
            .WithMany()
            .HasForeignKey(venta => venta.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.MetodoPago)
            .WithMany()
            .HasForeignKey(venta => venta.MetodoPagoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.Sucursal)
            .WithMany()
            .HasForeignKey(venta => venta.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VentaDetalle>()
            .Property(detalle => detalle.PrecioUnitario)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentaDetalle>()
            .Property(detalle => detalle.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VentaDetalle>()
            .Property(detalle => detalle.TasaImpuesto)
            .HasPrecision(5, 2);

        modelBuilder.Entity<VentaDetalle>()
            .HasOne(detalle => detalle.Venta)
            .WithMany(venta => venta.Detalles)
            .HasForeignKey(detalle => detalle.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VentaDetalle>()
            .HasOne(detalle => detalle.Producto)
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .Property(compra => compra.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Compra>()
            .Property(compra => compra.Impuestos)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Compra>()
            .Property(compra => compra.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Compra>()
            .Property(compra => compra.TasaCambio)
            .HasPrecision(18, 6);

        modelBuilder.Entity<Compra>()
            .HasIndex(compra => new { compra.ProveedorId, compra.NumeroDocumento })
            .IsUnique();

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Proveedor)
            .WithMany()
            .HasForeignKey(compra => compra.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Moneda)
            .WithMany()
            .HasForeignKey(compra => compra.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.MetodoPago)
            .WithMany()
            .HasForeignKey(compra => compra.MetodoPagoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Sucursal)
            .WithMany()
            .HasForeignKey(compra => compra.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CompraDetalle>()
            .Property(detalle => detalle.CostoUnitario)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CompraDetalle>()
            .Property(detalle => detalle.TasaImpuesto)
            .HasPrecision(5, 2);

        modelBuilder.Entity<CompraDetalle>()
            .Property(detalle => detalle.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CompraDetalle>()
            .Property(detalle => detalle.Impuesto)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CompraDetalle>()
            .Property(detalle => detalle.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CompraDetalle>()
            .HasOne(detalle => detalle.Compra)
            .WithMany(compra => compra.Detalles)
            .HasForeignKey(detalle => detalle.CompraId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CompraDetalle>()
            .HasOne(detalle => detalle.Producto)
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Impuesto>().HasData(
            new Impuesto { Id = 1, Nombre = "ISV general", Tasa = 15m, Activo = true },
            new Impuesto { Id = 2, Nombre = "Impuesto alcohol", Tasa = 18m, Activo = true },
            new Impuesto { Id = 3, Nombre = "Exento", Tasa = 0m, Activo = true }
        );

        modelBuilder.Entity<CategoriaProveedor>().HasData(
            new CategoriaProveedor { Id = 1, Nombre = "Papeleria", Activa = true },
            new CategoriaProveedor { Id = 2, Nombre = "Tecnologia", Activa = true },
            new CategoriaProveedor { Id = 3, Nombre = "Mobiliario", Activa = true },
            new CategoriaProveedor { Id = 4, Nombre = "Libros", Activa = true },
            new CategoriaProveedor { Id = 5, Nombre = "Material didactico", Activa = true }
        );

        modelBuilder.Entity<Moneda>().HasData(
            new Moneda { Id = 1, Codigo = "HNL", Nombre = "Lempira hondureno", Simbolo = "L", TasaCambioHnl = 1m, Activa = true }
        );

        modelBuilder.Entity<MetodoPago>().HasData(
            new MetodoPago { Id = 1, Nombre = "Efectivo", Activo = true },
            new MetodoPago { Id = 2, Nombre = "Tarjeta", Activo = true },
            new MetodoPago { Id = 3, Nombre = "Transferencia", Activo = true },
            new MetodoPago { Id = 4, Nombre = "Cheque", Activo = true }
        );

        modelBuilder.Entity<Sucursal>().HasData(
            new Sucursal { Id = 1, Nombre = "Principal", Direccion = "Tegucigalpa", Telefono = null, Activa = true }
        );

        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Codigo = "LIB-ESP-01", Nombre = "Libro de Español 1", Precio = 350m, ImpuestoId = 1, Exento = false },
            new Producto { Id = 2, Codigo = "LIB-MAT-01", Nombre = "Cuaderno de Matematicas", Precio = 175m, ImpuestoId = 1, Exento = false },
            new Producto { Id = 3, Codigo = "CAL-CIE-01", Nombre = "Calculadora Cientifica", Precio = 450m, ImpuestoId = 1, Exento = false },
            new Producto { Id = 4, Codigo = "JUG-CIE-01", Nombre = "Kit de Experimentos Cientificos", Precio = 890m, ImpuestoId = 1, Exento = false },
            new Producto { Id = 5, Codigo = "ART-ESC-01", Nombre = "Set de Lapices de Colores", Precio = 225m, ImpuestoId = 3, Exento = true }
        );

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 6, Nombre = "Ana Martinez", Telefono = "9999-1001", Correo = "ana.martinez@ejemplo.com", Direccion = "Colonia Centro, Tegucigalpa", Edad = 28, Sexo = "Femenino", Activo = true },
            new Cliente { Id = 7, Nombre = "Carlos Rodriguez", Telefono = "9999-1002", Correo = "carlos.rodriguez@ejemplo.com", Direccion = "Barrio Abajo, San Pedro Sula", Edad = 35, Sexo = "Masculino", Activo = true },
            new Cliente { Id = 8, Nombre = "Maria Lopez", Telefono = "9999-1003", Correo = "maria.lopez@ejemplo.com", Direccion = "Residencial El Bosque, Comayagua", Edad = 42, Sexo = "Femenino", Activo = true },
            new Cliente { Id = 9, Nombre = "Jose Hernandez", Telefono = "9999-1004", Correo = "jose.hernandez@ejemplo.com", Direccion = "Barrio El Centro, La Ceiba", Edad = 31, Sexo = "Masculino", Activo = false },
            new Cliente { Id = 10, Nombre = "Sofia Castro", Telefono = "9999-1005", Correo = "sofia.castro@ejemplo.com", Direccion = "Colonia Las Flores, Choluteca", Edad = 24, Sexo = "Femenino", Activo = true }
        );

        modelBuilder.Entity<Proveedor>().HasData(
            new Proveedor { Id = 1, RTN = "08011999123451", Nombre = "Papeleria Escolar Demo", CategoriaProveedorId = 1, SitioWeb = "https://papeleria-demo.example", CorreoElectronico = "ventas@papeleria-demo.example", Telefono = "2234-1001", Direccion = "Tegucigalpa", Estado = "Activo" },
            new Proveedor { Id = 2, RTN = "08011999123452", Nombre = "Tecnologia Educativa Demo", CategoriaProveedorId = 2, SitioWeb = "https://tecnologia-demo.example", CorreoElectronico = "contacto@tecnologia-demo.example", Telefono = "2234-1002", Direccion = "San Pedro Sula", Estado = "Activo" },
            new Proveedor { Id = 3, RTN = "08011999123453", Nombre = "Mobiliario Aula Demo", CategoriaProveedorId = 3, SitioWeb = null, CorreoElectronico = "info@mobiliario-demo.example", Telefono = "2234-1003", Direccion = "Comayagua", Estado = "Activo" },
            new Proveedor { Id = 4, RTN = "08011999123454", Nombre = "Editorial Aprender Demo", CategoriaProveedorId = 4, SitioWeb = "https://editorial-demo.example", CorreoElectronico = "pedidos@editorial-demo.example", Telefono = "2234-1004", Direccion = "La Ceiba", Estado = "Inactivo" },
            new Proveedor { Id = 5, RTN = "08011999123455", Nombre = "Material Didactico Demo", CategoriaProveedorId = 5, SitioWeb = null, CorreoElectronico = "ventas@didactico-demo.example", Telefono = "2234-1005", Direccion = "Choluteca", Estado = "Suspendido" }
        );

        modelBuilder.Entity<Compra>().HasData(
            new Compra { Id = 1, NumeroDocumento = "DEMO-COMP-001", Fecha = new DateTime(2026, 12, 1), ProveedorId = 1, MonedaId = 1, TasaCambio = 1m, MetodoPagoId = 1, SucursalId = 1, Estado = "Pendiente", Subtotal = 4800m, Impuestos = 450m, Total = 5250m, Observaciones = "Compra de demostracion. Pendiente de recepcion." },
            new Compra { Id = 2, NumeroDocumento = "DEMO-COMP-002", Fecha = new DateTime(2026, 12, 3), ProveedorId = 2, MonedaId = 1, TasaCambio = 1m, MetodoPagoId = 1, SucursalId = 1, Estado = "Pendiente", Subtotal = 760m, Impuestos = 114m, Total = 874m, Observaciones = "Compra de demostracion. Pendiente de recepcion." },
            new Compra { Id = 3, NumeroDocumento = "DEMO-COMP-003", Fecha = new DateTime(2026, 12, 4), ProveedorId = 3, MonedaId = 1, TasaCambio = 1m, MetodoPagoId = 1, SucursalId = 1, Estado = "Pendiente", Subtotal = 2100m, Impuestos = 315m, Total = 2415m, Observaciones = "Compra de demostracion. Pendiente de recepcion." }
        );

        modelBuilder.Entity<CompraDetalle>().HasData(
            new CompraDetalle { Id = 1, CompraId = 1, ProductoId = 1, Cantidad = 10, CostoUnitario = 300m, NombreImpuesto = "ISV general", TasaImpuesto = 15m, Subtotal = 3000m, Impuesto = 450m, Total = 3450m },
            new CompraDetalle { Id = 2, CompraId = 1, ProductoId = 5, Cantidad = 12, CostoUnitario = 150m, NombreImpuesto = "Exento", TasaImpuesto = 0m, Subtotal = 1800m, Impuesto = 0m, Total = 1800m },
            new CompraDetalle { Id = 3, CompraId = 2, ProductoId = 3, Cantidad = 2, CostoUnitario = 380m, NombreImpuesto = "ISV general", TasaImpuesto = 15m, Subtotal = 760m, Impuesto = 114m, Total = 874m },
            new CompraDetalle { Id = 4, CompraId = 3, ProductoId = 4, Cantidad = 3, CostoUnitario = 700m, NombreImpuesto = "ISV general", TasaImpuesto = 15m, Subtotal = 2100m, Impuesto = 315m, Total = 2415m }
        );

        modelBuilder.Entity<Empleado>().HasData(
            new Empleado { Id = 1, Identidad = "08011990123451", Nombre = "Laura Mejia", Direccion = "Tegucigalpa", Correo = "laura.mejia@empleados.example", Telefono = "9999-2001", Sexo = "Femenino", FechaNacimiento = new DateTime(1990, 4, 12), Estado = "Activo", Fotografia = null },
            new Empleado { Id = 2, Identidad = "08011985123452", Nombre = "Daniel Flores", Direccion = "San Pedro Sula", Correo = "daniel.flores@empleados.example", Telefono = "9999-2002", Sexo = "Masculino", FechaNacimiento = new DateTime(1985, 8, 23), Estado = "Activo", Fotografia = null },
            new Empleado { Id = 3, Identidad = "08011995123453", Nombre = "Karla Pineda", Direccion = "Comayagua", Correo = "karla.pineda@empleados.example", Telefono = "9999-2003", Sexo = "Femenino", FechaNacimiento = new DateTime(1995, 2, 5), Estado = "Activo", Fotografia = null },
            new Empleado { Id = 4, Identidad = "08011988123454", Nombre = "Mario Cruz", Direccion = "La Ceiba", Correo = "mario.cruz@empleados.example", Telefono = "9999-2004", Sexo = "Masculino", FechaNacimiento = new DateTime(1988, 11, 17), Estado = "Inactivo", Fotografia = null },
            new Empleado { Id = 5, Identidad = "08012000123455", Nombre = "Sofia Reyes", Direccion = "Choluteca", Correo = "sofia.reyes@empleados.example", Telefono = "9999-2005", Sexo = "Femenino", FechaNacimiento = new DateTime(2000, 6, 30), Estado = "Activo", Fotografia = null }
        );

    }
}

using System.Diagnostics;
using System.Globalization;
using ErpUnicah.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpUnicah.Models;

namespace ErpUnicah.Controllers;

public class HomeController(ErpContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var currentMonth = new DateTime(today.Year, today.Month, 1);
        var firstMonth = currentMonth.AddMonths(-5);
        var endOfPeriod = currentMonth.AddMonths(1);

        var sales = await context.Ventas
            .AsNoTracking()
            .Where(sale => sale.Fecha >= firstMonth && sale.Fecha < endOfPeriod)
            .Select(sale => new { sale.Fecha, sale.Total, sale.TasaCambio })
            .ToListAsync();

        var receivedPurchases = await context.Compras
            .AsNoTracking()
            .Where(purchase =>
                purchase.Estado == "Recibida" &&
                purchase.Fecha >= firstMonth &&
                purchase.Fecha < endOfPeriod)
            .Select(purchase => new { purchase.Fecha, purchase.Total, purchase.TasaCambio })
            .ToListAsync();

        var salesByMonth = sales
            .GroupBy(sale => (Year: sale.Fecha.Year, Month: sale.Fecha.Month))
            .ToDictionary(
                group => group.Key,
                group => (TotalHnl: group.Sum(sale => sale.Total * sale.TasaCambio), Count: group.Count()));

        var purchasesByMonth = receivedPurchases
            .GroupBy(purchase => (Year: purchase.Fecha.Year, Month: purchase.Fecha.Month))
            .ToDictionary(
                group => group.Key,
                group => (TotalHnl: group.Sum(purchase => purchase.Total * purchase.TasaCambio), Count: group.Count()));

        var culture = CultureInfo.GetCultureInfo("es");
        var months = new List<DashboardMonthViewModel>(6);
        for (var index = 0; index < 6; index++)
        {
            var month = firstMonth.AddMonths(index);
            var key = (Year: month.Year, Month: month.Month);
            salesByMonth.TryGetValue(key, out var monthlySales);
            purchasesByMonth.TryGetValue(key, out var monthlyPurchases);

            months.Add(new DashboardMonthViewModel
            {
                Etiqueta = month.ToString("MMM", culture).TrimEnd('.').ToUpper(culture),
                VentasHnl = monthlySales.TotalHnl,
                ComprasHnl = monthlyPurchases.TotalHnl
            });
        }

        var maximumMonthlyTotal = months
            .SelectMany(month => new[] { month.VentasHnl, month.ComprasHnl })
            .DefaultIfEmpty(0m)
            .Max();
        if (maximumMonthlyTotal > 0)
        {
            foreach (var month in months)
            {
                month.VentasPorcentaje = month.VentasHnl / maximumMonthlyTotal * 100m;
                month.ComprasPorcentaje = month.ComprasHnl / maximumMonthlyTotal * 100m;
            }
        }

        salesByMonth.TryGetValue((currentMonth.Year, currentMonth.Month), out var currentMonthSales);
        purchasesByMonth.TryGetValue((currentMonth.Year, currentMonth.Month), out var currentMonthPurchases);

        var recentSales = await context.Ventas
            .AsNoTracking()
            .OrderByDescending(sale => sale.Fecha)
            .ThenByDescending(sale => sale.Id)
            .Take(5)
            .Select(sale => new
            {
                sale.NumeroFactura,
                sale.Fecha,
                Cliente = sale.Cliente == null ? "Sin cliente" : sale.Cliente.Nombre,
                sale.Total,
                sale.TasaCambio
            })
            .ToListAsync();

        var recentPurchases = await context.Compras
            .AsNoTracking()
            .Where(purchase => purchase.Estado != "Cancelada")
            .OrderByDescending(purchase => purchase.Fecha)
            .ThenByDescending(purchase => purchase.Id)
            .Take(5)
            .Select(purchase => new
            {
                purchase.Id,
                purchase.Fecha,
                purchase.Estado,
                Proveedor = purchase.Proveedor == null ? "Sin proveedor" : purchase.Proveedor.Nombre,
                purchase.Total,
                purchase.TasaCambio
            })
            .ToListAsync();

        var model = new DashboardViewModel
        {
            TotalProductos = await context.Productos.CountAsync(),
            TotalClientes = await context.Clientes.CountAsync(),
            ProveedoresActivos = await context.Proveedores.CountAsync(proveedor => proveedor.Estado == "Activo"),
            AlertasExistencia = await context.InventariosPorSucursal.CountAsync(
                inventory => inventory.Existencia <= inventory.ExistenciaMinima),
            ComprasPendientes = await context.Compras.CountAsync(purchase => purchase.Estado == "Pendiente"),
            VentasMesHnl = currentMonthSales.TotalHnl,
            VentasMesCantidad = currentMonthSales.Count,
            ComprasRecibidasMesHnl = currentMonthPurchases.TotalHnl,
            ComprasRecibidasMesCantidad = currentMonthPurchases.Count,
            Meses = months,
            VentasRecientes = recentSales
                .Select(sale => new DashboardRecentSaleViewModel
                {
                    NumeroFactura = sale.NumeroFactura,
                    Cliente = sale.Cliente,
                    Fecha = sale.Fecha,
                    TotalHnl = sale.Total * sale.TasaCambio
                })
                .ToList(),
            ComprasRecientes = recentPurchases
                .Select(purchase => new DashboardRecentPurchaseViewModel
                {
                    NumeroCompra = $"COMP-{purchase.Id:D6}",
                    Proveedor = purchase.Proveedor,
                    Fecha = purchase.Fecha,
                    Estado = purchase.Estado,
                    TotalHnl = purchase.Total * purchase.TasaCambio
                })
                .ToList(),
            AlertasRecientes = await context.InventariosPorSucursal
                .AsNoTracking()
                .Where(inventory => inventory.Existencia <= inventory.ExistenciaMinima)
                .OrderBy(inventory => inventory.Existencia)
                .ThenBy(inventory => inventory.Producto == null ? string.Empty : inventory.Producto.Nombre)
                .Take(5)
                .Select(inventory => new DashboardStockAlertViewModel
                {
                    Producto = inventory.Producto == null ? "Producto" : inventory.Producto.Nombre,
                    Sucursal = inventory.Sucursal == null ? "Sucursal" : inventory.Sucursal.Nombre,
                    Existencia = inventory.Existencia,
                    ExistenciaMinima = inventory.ExistenciaMinima
                })
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

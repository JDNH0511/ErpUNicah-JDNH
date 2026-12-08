namespace ErpUnicah.Models;

public class DashboardViewModel
{
    public int TotalProductos { get; set; }

    public int TotalClientes { get; set; }

    public int ProveedoresActivos { get; set; }

    public int AlertasExistencia { get; set; }

    public int ComprasPendientes { get; set; }

    public decimal VentasMesHnl { get; set; }

    public int VentasMesCantidad { get; set; }

    public decimal ComprasRecibidasMesHnl { get; set; }

    public int ComprasRecibidasMesCantidad { get; set; }

    public List<DashboardMonthViewModel> Meses { get; set; } = [];

    public List<DashboardRecentSaleViewModel> VentasRecientes { get; set; } = [];

    public List<DashboardRecentPurchaseViewModel> ComprasRecientes { get; set; } = [];

    public List<DashboardStockAlertViewModel> AlertasRecientes { get; set; } = [];
}

public class DashboardMonthViewModel
{
    public string Etiqueta { get; set; } = string.Empty;

    public decimal VentasHnl { get; set; }

    public decimal ComprasHnl { get; set; }

    public decimal VentasPorcentaje { get; set; }

    public decimal ComprasPorcentaje { get; set; }
}

public class DashboardRecentSaleViewModel
{
    public string NumeroFactura { get; set; } = string.Empty;

    public string Cliente { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public decimal TotalHnl { get; set; }
}

public class DashboardRecentPurchaseViewModel
{
    public string NumeroCompra { get; set; } = string.Empty;

    public string Proveedor { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public string Estado { get; set; } = string.Empty;

    public decimal TotalHnl { get; set; }
}

public class DashboardStockAlertViewModel
{
    public string Producto { get; set; } = string.Empty;

    public string Sucursal { get; set; } = string.Empty;

    public int Existencia { get; set; }

    public int ExistenciaMinima { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class VentaDetalle
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    [Display(Name = "Precio unitario")]
    public decimal PrecioUnitario { get; set; }

    [Display(Name = "Exento")]
    public bool Exento { get; set; }

    [Display(Name = "Tasa de impuesto (%)")]
    public decimal TasaImpuesto { get; set; } = 15m;

    [Display(Name = "Subtotal")]
    public decimal Subtotal { get; set; }
}

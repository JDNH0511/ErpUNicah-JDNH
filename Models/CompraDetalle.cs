using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class CompraDetalle
{
    public int Id { get; set; }

    public int CompraId { get; set; }
    public Compra? Compra { get; set; }

    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; }

    [Display(Name = "Costo unitario")]
    public decimal CostoUnitario { get; set; }

    [StringLength(80)]
    public string NombreImpuesto { get; set; } = string.Empty;

    [Display(Name = "Tasa de impuesto (%)")]
    public decimal TasaImpuesto { get; set; }

    [Display(Name = "Subtotal")]
    public decimal Subtotal { get; set; }

    [Display(Name = "Impuesto")]
    public decimal Impuesto { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }
}

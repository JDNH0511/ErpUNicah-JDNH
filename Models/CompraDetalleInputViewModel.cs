using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class CompraDetalleInputViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un impuesto.")]
    [Display(Name = "Impuesto")]
    public int ImpuestoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "El costo unitario debe ser mayor que cero.")]
    [Display(Name = "Costo unitario")]
    public decimal CostoUnitario { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class VentaDetalleInputViewModel
{
    [Required(ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;
}

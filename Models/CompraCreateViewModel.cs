using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class CompraCreateViewModel
{
    [Required(ErrorMessage = "Seleccione un proveedor.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una moneda.")]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un metodo de pago.")]
    [Display(Name = "Metodo de pago")]
    public int MetodoPagoId { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una sucursal.")]
    [Display(Name = "Sucursal")]
    public int SucursalId { get; set; } = 1;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public List<CompraDetalleInputViewModel> Detalles { get; set; } = new();
}

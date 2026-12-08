using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class VentaCreateViewModel
{
    [Required(ErrorMessage = "Seleccione un cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una moneda.")]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un metodo de pago.")]
    [Display(Name = "Metodo de pago")]
    public int MetodoPagoId { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una sucursal.")]
    [Display(Name = "Sucursal")]
    public int SucursalId { get; set; } = 1;

    public List<VentaDetalleInputViewModel> Detalles { get; set; } = new();
}

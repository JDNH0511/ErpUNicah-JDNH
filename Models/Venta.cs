using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Venta
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Numero de factura")]
    public string NumeroFactura { get; set; } = string.Empty;

    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; }

    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    [Display(Name = "Moneda")]
    public int MonedaId { get; set; }

    public Moneda? Moneda { get; set; }

    [Display(Name = "Tasa de cambio a HNL")]
    public decimal TasaCambio { get; set; }

    [Display(Name = "Metodo de pago")]
    public int MetodoPagoId { get; set; }

    public MetodoPago? MetodoPago { get; set; }

    [Display(Name = "Sucursal")]
    public int SucursalId { get; set; }

    public Sucursal? Sucursal { get; set; }

    [Display(Name = "Subtotal")]
    public decimal Subtotal { get; set; }

    [Display(Name = "ISV")]
    public decimal Isv { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }

    public ICollection<VentaDetalle> Detalles { get; set; } = new List<VentaDetalle>();
}

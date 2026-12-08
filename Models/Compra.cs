using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ErpUnicah.Models;

public class Compra
{
    public int Id { get; set; }

    [NotMapped]
    [Display(Name = "Numero de compra")]
    public string NumeroCompra => Id == 0 ? "Se asignara al guardar" : $"COMP-{Id:D6}";

    [Required(ErrorMessage = "El numero de documento es obligatorio.")]
    [StringLength(50)]
    [Display(Name = "Documento del proveedor")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; }

    [Display(Name = "Fecha de recepcion")]
    public DateTime? FechaRecepcion { get; set; }

    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    public Proveedor? Proveedor { get; set; }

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

    [Required]
    [RegularExpression("^(Pendiente|Recibida|Cancelada)$")]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Pendiente";

    [Display(Name = "Subtotal")]
    public decimal Subtotal { get; set; }

    [Display(Name = "Impuestos")]
    public decimal Impuestos { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public ICollection<CompraDetalle> Detalles { get; set; } = new List<CompraDetalle>();
}

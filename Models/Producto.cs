using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    [Display(Name = "Impuesto")]
    public int ImpuestoId { get; set; }

    public Impuesto? Impuesto { get; set; }

    [Range(typeof(decimal), "0.0000000000000000000000000001", "79228162514264337593543950335")]
    public decimal Precio { get; set; }

    public bool Exento { get; set; }

    public ICollection<InventarioSucursal> InventariosPorSucursal { get; set; } = new List<InventarioSucursal>();
}

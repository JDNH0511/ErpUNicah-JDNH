using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class InventarioSucursal
{
    public int Id { get; set; }

    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }

    [Display(Name = "Sucursal")]
    public int SucursalId { get; set; }

    public Sucursal? Sucursal { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Existencia")]
    public int Existencia { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Existencia minima")]
    public int ExistenciaMinima { get; set; }
}

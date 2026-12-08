using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class InventarioSucursalViewModel
{
    public int Id { get; set; }

    public string Producto { get; set; } = string.Empty;

    public string Sucursal { get; set; } = string.Empty;

    public int SucursalId { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Existencia")]
    public int Existencia { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Existencia minima")]
    public int ExistenciaMinima { get; set; }
}

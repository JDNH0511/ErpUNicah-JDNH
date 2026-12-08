using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Sucursal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la sucursal es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Direccion")]
    public string? Direccion { get; set; }

    [Phone]
    [StringLength(30)]
    [Display(Name = "Telefono")]
    public string? Telefono { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;
}

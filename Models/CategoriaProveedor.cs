using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class CategoriaProveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la categoria es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;
}

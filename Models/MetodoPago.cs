using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class MetodoPago
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del metodo de pago es obligatorio.")]
    [StringLength(80)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Moneda
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El codigo de moneda es obligatorio.")]
    [StringLength(3, MinimumLength = 3)]
    [RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "El codigo debe tener tres letras, por ejemplo HNL o USD.")]
    [Display(Name = "Codigo")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El simbolo es obligatorio.")]
    [StringLength(8)]
    [Display(Name = "Simbolo")]
    public string Simbolo { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.000001", "79228162514264337593543950335",
        ErrorMessage = "La tasa debe ser mayor que cero.")]
    [Display(Name = "Tasa por unidad en HNL")]
    public decimal TasaCambioHnl { get; set; } = 1m;

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;
}

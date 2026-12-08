using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono es obligatorio.")]
    [StringLength(30)]
    [Phone]
    [Display(Name = "Telefono")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La direccion es obligatoria.")]
    [StringLength(250)]
    [Display(Name = "Direccion")]
    public string Direccion { get; set; } = string.Empty;

    [Range(0, 120, ErrorMessage = "La edad debe estar entre 0 y 120 anos.")]
    [Display(Name = "Edad")]
    public int Edad { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [StringLength(30)]
    [Display(Name = "Sexo")]
    public string Sexo { get; set; } = string.Empty;

    [Display(Name = "Activo")]
    public bool Activo { get; set; }
}

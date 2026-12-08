using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class CambiarContrasenaViewModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contrasena es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contrasena debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contrasena")]
    public string Contrasena { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme la contrasena.")]
    [Compare(nameof(Contrasena), ErrorMessage = "Las contrasenas no coinciden.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contrasena")]
    public string ConfirmarContrasena { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
}

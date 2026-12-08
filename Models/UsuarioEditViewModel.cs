using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class UsuarioEditViewModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo electronico")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione un rol.")]
    [RegularExpression("^(Admin|Empleado)$", ErrorMessage = "Seleccione un rol valido.")]
    public string Rol { get; set; } = "Empleado";

    [Display(Name = "Cuenta activa")]
    public bool Activo { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class UsuarioCreateViewModel
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo electronico")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contrasena es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contrasena debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contrasena")]
    public string Contrasena { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione un rol.")]
    [RegularExpression("^(Admin|Empleado)$", ErrorMessage = "Seleccione un rol valido.")]
    public string Rol { get; set; } = "Empleado";
}

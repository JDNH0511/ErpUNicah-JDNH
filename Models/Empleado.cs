using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Empleado
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La identidad es obligatoria.")]
    [StringLength(30)]
    [Display(Name = "Identidad")]
    public string Identidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La direccion es obligatoria.")]
    [StringLength(250)]
    [Display(Name = "Direccion")]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo electronico")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono es obligatorio.")]
    [StringLength(30)]
    [Phone(ErrorMessage = "Ingrese un telefono valido.")]
    [Display(Name = "Telefono")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione el sexo.")]
    [RegularExpression("^(Masculino|Femenino|Otro)$", ErrorMessage = "Seleccione una opcion valida.")]
    [Display(Name = "Sexo")]
    public string Sexo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateTime FechaNacimiento { get; set; }

    [Required]
    [RegularExpression("^(Activo|Inactivo|Suspendido)$", ErrorMessage = "Seleccione un estado valido.")]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Activo";

    [StringLength(300)]
    [Display(Name = "Fotografia")]
    public string? Fotografia { get; set; }
}

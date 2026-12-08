using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El RTN es obligatorio.")]
    [StringLength(30)]
    [Display(Name = "RTN")]
    public string RTN { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoria.")]
    [Display(Name = "Categoria")]
    public int CategoriaProveedorId { get; set; }

    public CategoriaProveedor? CategoriaProveedor { get; set; }

    [StringLength(250)]
    [Url(ErrorMessage = "Ingrese una URL valida.")]
    [Display(Name = "Sitio web o URL")]
    public string? SitioWeb { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo electronico")]
    public string? CorreoElectronico { get; set; }

    [StringLength(30)]
    [Phone(ErrorMessage = "Ingrese un telefono valido.")]
    [Display(Name = "Telefono")]
    public string? Telefono { get; set; }

    [StringLength(250)]
    [Display(Name = "Direccion")]
    public string? Direccion { get; set; }

    [Required]
    [RegularExpression("^(Activo|Inactivo|Suspendido)$", ErrorMessage = "Seleccione un estado valido.")]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Activo";
}

using System.ComponentModel.DataAnnotations;

public enum Departamento
{
    Frutas,
    Verduras,
    Lacteos
}

public class Producto
{
    [Required(ErrorMessage = "El número de inventario es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe ser entero positivo mayor a 0")]
    public int? Inventario { get; set; }

    [Required(ErrorMessage = "El nombre no debe ser vacío.")]
    [MaxLength(200, ErrorMessage = "El nombre no puede exceder los 200 caracteres.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un departamento.")]
    public Departamento? Departamento { get; set; }
}


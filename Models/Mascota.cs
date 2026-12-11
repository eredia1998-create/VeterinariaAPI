using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.Models;

public class Mascota
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Especie { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Raza { get; set; }

    public int Edad { get; set; }

    [MaxLength(20)]
    public string? Sexo { get; set; }

    // Clave foránea
    public int PropietarioId { get; set; }

    // Navegación hacia el propietario
    public Propietario? Propietario { get; set; }
}
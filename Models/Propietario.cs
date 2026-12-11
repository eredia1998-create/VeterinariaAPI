using System.ComponentModel.DataAnnotations;

namespace VeterinariaAPI.Models;

public class Propietario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Correo { get; set; }

    // Un propietario puede tener varias mascotas
    public ICollection<Mascota> Mascotas { get; set; }
        = new List<Mascota>();
}
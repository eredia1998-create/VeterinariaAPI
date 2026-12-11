namespace VeterinariaAPI.DTOs;

public record CrearPropietarioDto(
    string Nombre,
    string Telefono,
    string? Correo
);
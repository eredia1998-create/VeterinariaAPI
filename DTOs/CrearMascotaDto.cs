namespace VeterinariaAPI.DTOs;

public record CrearMascotaDto(
    string Nombre,
    string Especie,
    string? Raza,
    int Edad,
    string? Sexo,
    int PropietarioId
);
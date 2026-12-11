using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Data;
using VeterinariaAPI.DTOs;
using VeterinariaAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// CONEXIÓN CON POSTGRESQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// ======================================
// RUTA PRINCIPAL
// ======================================

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        sistema = "Sistema de Gestión Veterinaria",
        version = "3.0.0",
        mensaje = "API funcionando correctamente"
    });
});

// ======================================
// REGISTRAR PROPIETARIO
// ======================================

app.MapPost("/api/propietarios", async (
    CrearPropietarioDto dto,
    AppDbContext context) =>
{
    if (string.IsNullOrWhiteSpace(dto.Nombre) ||
        string.IsNullOrWhiteSpace(dto.Telefono))
    {
        return Results.BadRequest(new
        {
            mensaje = "Nombre y teléfono son obligatorios."
        });
    }

    var propietario = new Propietario
    {
        Nombre = dto.Nombre,
        Telefono = dto.Telefono,
        Correo = dto.Correo
    };

    context.Propietarios.Add(propietario);
    await context.SaveChangesAsync();

    return Results.Created(
        $"/api/propietarios/{propietario.Id}",
        propietario
    );
});

// ======================================
// CONSULTAR PROPIETARIOS Y SUS MASCOTAS
// ======================================

app.MapGet("/api/propietarios", async (
    AppDbContext context) =>
{
    var propietarios = await context.Propietarios
        .Select(p => new
        {
            p.Id,
            p.Nombre,
            p.Telefono,
            p.Correo,
            Mascotas = p.Mascotas.Select(m => new
            {
                m.Id,
                m.Nombre,
                m.Especie,
                m.Raza,
                m.Edad,
                m.Sexo
            }).ToList()
        })
        .ToListAsync();

    return Results.Ok(propietarios);
});

// ======================================
// CONSULTAR PROPIETARIO POR ID
// ======================================

app.MapGet("/api/propietarios/{id:int}", async (
    int id,
    AppDbContext context) =>
{
    var propietario = await context.Propietarios
        .Where(p => p.Id == id)
        .Select(p => new
        {
            p.Id,
            p.Nombre,
            p.Telefono,
            p.Correo,
            Mascotas = p.Mascotas.Select(m => new
            {
                m.Id,
                m.Nombre,
                m.Especie,
                m.Raza,
                m.Edad,
                m.Sexo
            }).ToList()
        })
        .FirstOrDefaultAsync();

    return propietario is null
        ? Results.NotFound(new { mensaje = "Propietario no encontrado." })
        : Results.Ok(propietario);
});

// ======================================
// REGISTRAR MASCOTA
// ======================================

app.MapPost("/api/mascotas", async (
    CrearMascotaDto dto,
    AppDbContext context) =>
{
    if (string.IsNullOrWhiteSpace(dto.Nombre) ||
        string.IsNullOrWhiteSpace(dto.Especie) ||
        dto.Edad < 0)
    {
        return Results.BadRequest(new
        {
            mensaje = "Los datos de la mascota son inválidos."
        });
    }

    var propietarioExiste = await context.Propietarios
        .AnyAsync(p => p.Id == dto.PropietarioId);

    if (!propietarioExiste)
    {
        return Results.BadRequest(new
        {
            mensaje = "El propietario indicado no existe."
        });
    }

    var mascota = new Mascota
    {
        Nombre = dto.Nombre,
        Especie = dto.Especie,
        Raza = dto.Raza,
        Edad = dto.Edad,
        Sexo = dto.Sexo,
        PropietarioId = dto.PropietarioId
    };

    context.Mascotas.Add(mascota);
    await context.SaveChangesAsync();

    return Results.Created(
        $"/api/mascotas/{mascota.Id}",
        mascota
    );
});

// ======================================
// CONSULTAR TODAS LAS MASCOTAS
// ======================================

app.MapGet("/api/mascotas", async (
    AppDbContext context) =>
{
    var mascotas = await context.Mascotas
        .Select(m => new
        {
            m.Id,
            m.Nombre,
            m.Especie,
            m.Raza,
            m.Edad,
            m.Sexo,
            Propietario = new
            {
                m.Propietario!.Id,
                m.Propietario.Nombre,
                m.Propietario.Telefono
            }
        })
        .ToListAsync();

    return Results.Ok(mascotas);
});

// ======================================
// CONSULTAR MASCOTAS DE UN PROPIETARIO
// ======================================

app.MapGet("/api/propietarios/{id:int}/mascotas", async (
    int id,
    AppDbContext context) =>
{
    var existe = await context.Propietarios
        .AnyAsync(p => p.Id == id);

    if (!existe)
    {
        return Results.NotFound(new
        {
            mensaje = "Propietario no encontrado."
        });
    }

    var mascotas = await context.Mascotas
        .Where(m => m.PropietarioId == id)
        .Select(m => new
        {
            m.Id,
            m.Nombre,
            m.Especie,
            m.Raza,
            m.Edad,
            m.Sexo,
            m.PropietarioId
        })
        .ToListAsync();

    return Results.Ok(mascotas);
});

// ======================================
// CONSULTAR MASCOTA POR ID
// ======================================

app.MapGet("/api/mascotas/{id:int}", async (
    int id,
    AppDbContext context) =>
{
    var mascota = await context.Mascotas
        .Where(m => m.Id == id)
        .Select(m => new
        {
            m.Id,
            m.Nombre,
            m.Especie,
            m.Raza,
            m.Edad,
            m.Sexo,
            Propietario = new
            {
                m.Propietario!.Id,
                m.Propietario.Nombre,
                m.Propietario.Telefono
            }
        })
        .FirstOrDefaultAsync();

    return mascota is null
        ? Results.NotFound(new { mensaje = "Mascota no encontrada." })
        : Results.Ok(mascota);
});

// ======================================
// INICIAR API
// ======================================

app.Run();
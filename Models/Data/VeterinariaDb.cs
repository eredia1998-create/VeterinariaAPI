using System;
using System.Collections.Generic;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Data
{
    public static class VeterinariaDb
    {
        public static List<Mascota> Mascotas { get; set; } = new List<Mascota>
        {
            new Mascota
            {
                Uuid = Guid.Parse("a1111111-1111-4111-8111-111111111111"),
                Nombre = "Max",
                Especie = "Perro",
                Raza = "Labrador",
                Edad = 3,
                Sexo = "Macho",
                Propietario = "Juan Pérez",
                TelefonoPropietario = "809-555-1234"
            },
            new Mascota
            {
                Uuid = Guid.Parse("b2222222-2222-4222-8222-222222222222"),
                Nombre = "Luna",
                Especie = "Gato",
                Raza = "Siamés",
                Edad = 2,
                Sexo = "Hembra",
                Propietario = "María Rodríguez",
                TelefonoPropietario = "809-555-5678"
            }
        };
    }
}


using System.Collections.Generic;

namespace Clinicaa.Models;

public class Dueno : Persona
{
    public List<Animal> Animales { get; set; } = new();
}
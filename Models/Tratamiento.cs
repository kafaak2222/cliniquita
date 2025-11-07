using System;

namespace Clinicaa.Models;

public class Tratamiento
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    public int VeterinarioId { get; set; }
    public Veterinario? Veterinario { get; set; }

    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }
}
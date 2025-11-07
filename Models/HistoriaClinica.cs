using System.Collections.Generic;

namespace Clinicaa.Models;

public class HistoriaClinica
{
    public int Id { get; set; }
    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }
    public List<Tratamiento> Tratamientos { get; set; } = new();
}
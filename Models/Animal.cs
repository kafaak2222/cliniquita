namespace Clinicaa.Models;

public class Animal
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Especie { get; set; } = "";
    public int Edad { get; set; }

    public int DuenoId { get; set; }
    public Dueno? Dueno { get; set; }

    public HistoriaClinica? Historia { get; set; }
}
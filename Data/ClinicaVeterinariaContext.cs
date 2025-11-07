using Microsoft.EntityFrameworkCore;
using Clinicaa.Models;

namespace Clinicaa.Data;

public class ClinicaVeterinariaContext : DbContext
{
    public ClinicaVeterinariaContext(DbContextOptions<ClinicaVeterinariaContext> options) : base(options) { }

    public DbSet<Dueno> Duenos => Set<Dueno>();
    public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
    public DbSet<Animal> Animales => Set<Animal>();
    public DbSet<HistoriaClinica> Historias => Set<HistoriaClinica>();
    public DbSet<Tratamiento> Tratamientos => Set<Tratamiento>();
}
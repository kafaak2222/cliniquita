using Clinicaa.Data;
using Clinicaa.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// ===============================
//  CONFIGURACIÓN DE SERVICIOS
// ===============================
builder.Services.AddDbContext<ClinicaVeterinariaContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=clinica.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureHttpJsonOptions(options => {
    // Maneja referencias circulares y evita el error de profundidad
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
    options.SerializerOptions.MaxDepth = 128;
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.MapGet("/", () => Results.Ok("✅ API Clínica Veterinaria funcionando correctamente"));

// ===============================
//  ENDPOINTS - DUEÑOS
// ===============================
app.MapGet("/api/duenos", async (ClinicaVeterinariaContext db) => await db.Duenos.Include(d => d.Animales).ToListAsync());

app.MapGet("/api/duenos/{id}", async (ClinicaVeterinariaContext db, int id) =>
    await db.Duenos.Include(d => d.Animales).FirstOrDefaultAsync(d => d.Id == id) is Dueno d ? Results.Ok(d) : Results.NotFound());

app.MapPost("/api/duenos", async (ClinicaVeterinariaContext db, Dueno dueno) =>
{
    db.Duenos.Add(dueno);
    await db.SaveChangesAsync();
    return Results.Created($"/duenos/{dueno.Id}", dueno);
});

app.MapPut("/api/duenos/{id}", async (ClinicaVeterinariaContext db, int id, Dueno input) =>
{
    var dueno = await db.Duenos.FindAsync(id);
    if (dueno is null) return Results.NotFound();

    dueno.Nombre = input.Nombre;
    dueno.Direccion = input.Direccion;
    dueno.Telefono = input.Telefono;

    await db.SaveChangesAsync();
    return Results.Ok(dueno);
});

app.MapDelete("/api/duenos/{id}", async (ClinicaVeterinariaContext db, int id) =>
{
    var dueno = await db.Duenos.FindAsync(id);
    if (dueno is null) return Results.NotFound();

    db.Duenos.Remove(dueno);
    await db.SaveChangesAsync();
    return Results.Ok(new { mensaje = "Dueño eliminado correctamente" });
});

// ===============================
//  ENDPOINTS - VETERINARIOS
// ===============================
app.MapGet("/api/veterinarios", async (ClinicaVeterinariaContext db) => await db.Veterinarios.ToListAsync());

app.MapGet("/api/veterinarios/{id}", async (ClinicaVeterinariaContext db, int id) =>
    await db.Veterinarios.FindAsync(id) is Veterinario v ? Results.Ok(v) : Results.NotFound());

app.MapPost("/api/veterinarios", async (ClinicaVeterinariaContext db, Veterinario vet) =>
{
    db.Veterinarios.Add(vet);
    await db.SaveChangesAsync();
    return Results.Created($"/api/veterinarios/{vet.Id}", vet);
});

app.MapPut("/api/veterinarios/{id}", async (ClinicaVeterinariaContext db, int id, Veterinario input) =>
{
    var vet = await db.Veterinarios.FindAsync(id);
    if (vet is null) return Results.NotFound();

    vet.Nombre = input.Nombre;
    vet.Direccion = input.Direccion;
    vet.Telefono = input.Telefono;
    vet.Especialidad = input.Especialidad;

    await db.SaveChangesAsync();
    return Results.Ok(vet);
});

app.MapDelete("/api/veterinarios/{id}", async (ClinicaVeterinariaContext db, int id) =>
{
    var vet = await db.Veterinarios.FindAsync(id);
    if (vet is null) return Results.NotFound();

    db.Veterinarios.Remove(vet);
    await db.SaveChangesAsync();
    return Results.Ok(new { mensaje = "Veterinario eliminado correctamente" });
});

// ===============================
//  ENDPOINTS - ANIMALES
// ===============================
app.MapGet("/api/animales", async (ClinicaVeterinariaContext db) =>
    await db.Animales.Include(a => a.Dueno).Include(a => a.Historia).ThenInclude(h => h.Tratamientos).ToListAsync());

app.MapGet("/api/animales/{id}", async (ClinicaVeterinariaContext db, int id) =>
    await db.Animales.Include(a => a.Dueno)
                     .Include(a => a.Historia).ThenInclude(h => h.Tratamientos)
                     .FirstOrDefaultAsync(a => a.Id == id) is Animal a ? Results.Ok(a) : Results.NotFound());

app.MapPost("/api/animales", async (ClinicaVeterinariaContext db, Animal animal) =>
{
    // Si viene con Historia vacía, crearla
    if (animal.Historia is null)
    {
        animal.Historia = new HistoriaClinica { Tratamientos = new List<Tratamiento>() };
    }

    db.Animales.Add(animal);
    await db.SaveChangesAsync();
    return Results.Created($"/api/animales/{animal.Id}", animal);
});

app.MapPut("/api/animales/{id}", async (ClinicaVeterinariaContext db, int id, Animal input) =>
{
    var animal = await db.Animales.FindAsync(id);
    if (animal is null) return Results.NotFound();

    animal.Nombre = input.Nombre;
    animal.Especie = input.Especie;
    animal.Edad = input.Edad;
    animal.DuenoId = input.DuenoId;

    await db.SaveChangesAsync();
    return Results.Ok(animal);
});

app.MapDelete("/api/animales/{id}", async (ClinicaVeterinariaContext db, int id) =>
{
    var animal = await db.Animales.FindAsync(id);
    if (animal is null) return Results.NotFound();

    db.Animales.Remove(animal);
    await db.SaveChangesAsync();
    return Results.Ok(new { mensaje = "Animal eliminado correctamente" });
});

// ===============================
//  ENDPOINTS - TRATAMIENTOS
// ===============================
app.MapGet("/api/tratamientos", async (ClinicaVeterinariaContext db) =>
    await db.Tratamientos.Include(t => t.Veterinario).ToListAsync());

app.MapGet("/api/tratamientos/{id}", async (ClinicaVeterinariaContext db, int id) =>
    await db.Tratamientos.Include(t => t.Veterinario).FirstOrDefaultAsync(t => t.Id == id) is Tratamiento t ? Results.Ok(t) : Results.NotFound());

app.MapPost("/api/tratamientos", async (ClinicaVeterinariaContext db, Tratamiento tratamiento) =>
{
    // Validar existencia de veterinario y animal
    var vet = await db.Veterinarios.FindAsync(tratamiento.VeterinarioId);
    var animal = await db.Animales.FindAsync(tratamiento.AnimalId);
    if (vet is null || animal is null) return Results.BadRequest("Veterinario o Animal no existen");

    // Asociar tratamiento a historia del animal
    var historia = await db.Historias.Include(h => h.Tratamientos).FirstOrDefaultAsync(h => h.AnimalId == animal.Id);
    if (historia is null)
    {
        historia = new HistoriaClinica { AnimalId = animal.Id, Tratamientos = new List<Tratamiento>() };
        db.Historias.Add(historia);
        await db.SaveChangesAsync();
    }

    tratamiento.Fecha = tratamiento.Fecha == default ? DateTime.UtcNow : tratamiento.Fecha;
    historia.Tratamientos.Add(tratamiento);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tratamientos/{tratamiento.Id}", tratamiento);
});

app.MapPut("/api/tratamientos/{id}", async (ClinicaVeterinariaContext db, int id, Tratamiento input) =>
{
    var tratamiento = await db.Tratamientos.FindAsync(id);
    if (tratamiento is null) return Results.NotFound();

    tratamiento.Descripcion = input.Descripcion;
    tratamiento.Fecha = input.Fecha;
    tratamiento.VeterinarioId = input.VeterinarioId;
    tratamiento.AnimalId = input.AnimalId;

    await db.SaveChangesAsync();
    return Results.Ok(tratamiento);
});

app.MapDelete("/api/tratamientos/{id}", async (ClinicaVeterinariaContext db, int id) =>
{
    var tratamiento = await db.Tratamientos.FindAsync(id);
    if (tratamiento is null) return Results.NotFound();

    db.Tratamientos.Remove(tratamiento);
    await db.SaveChangesAsync();
    return Results.Ok(new { mensaje = "Tratamiento eliminado correctamente" });
});

app.UseStatusCodePages(async ctx =>
{
    var response = ctx.HttpContext.Response;
    if (response.StatusCode == 404 && !response.HasStarted)
    {
        response.ContentType = "application/json";
        await response.WriteAsync(JsonSerializer.Serialize(new { mensaje = "Recurso no encontrado" }));
    }
});

app.Run();
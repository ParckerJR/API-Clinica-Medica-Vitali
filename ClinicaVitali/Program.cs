using ClinicaVitali.Autenticacion;
using ClinicaVitali.Data;
using ClinicaVitali.Servicios;
using ClinicaVitali.Modelo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
    options.JsonSerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
});

var rutaArchivos = Path.Combine(builder.Environment.ContentRootPath, "Archivos");
Directory.CreateDirectory(rutaArchivos);

builder.Services.AddSingleton(new JsonFileStore<Paciente>(Path.Combine(rutaArchivos, "pacientes.json")));
builder.Services.AddSingleton(new JsonFileStore<Medico>(Path.Combine(rutaArchivos, "medicos.json")));
builder.Services.AddSingleton(new JsonFileStore<CitaMedica>(Path.Combine(rutaArchivos, "citas.json")));

builder.Services.AddSingleton<PacienteService>();
builder.Services.AddSingleton<MedicoService>();
builder.Services.AddSingleton<CitaService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseMiddleware<BasicAuthenticationMiddleware>();

app.MapGet("/", () => Results.Ok(new
{
    sistema = "API Gestión de Clínica Médica Vitali",
    descripcion = "API REST para administrar pacientes, médicos y citas médicas.",
    autenticacion = "Basic",
    endpoints = new[] { "/api/pacientes", "/api/medicos", "/api/citas" }
}));

app.MapGet("/health", () => Results.Ok(new { estado = "API funcionando" }));
app.MapControllers();

app.Run();

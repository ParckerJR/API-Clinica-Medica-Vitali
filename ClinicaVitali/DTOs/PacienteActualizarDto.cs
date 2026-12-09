namespace ClinicaVitali.DTOs;

public class PacienteActualizarDto
{
    public string? Nombre { get; set; }
    public string? Cedula { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public string? Genero { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? EstadoClinico { get; set; }
}

namespace ClinicaVitali.DTOs;

public class CitaActualizarDto
{
    public int? IdPaciente { get; set; }
    public int? IdMedico { get; set; }
    public DateOnly? Fecha { get; set; }
    public TimeOnly? Hora { get; set; }
    public string? Especialidad { get; set; }
    public string? Estado { get; set; }
}

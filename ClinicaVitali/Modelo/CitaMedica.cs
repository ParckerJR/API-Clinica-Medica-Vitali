namespace ClinicaVitali.Modelo;

public class CitaMedica
{
    public int Id { get; set; }
    public int IdPaciente { get; set; }
    public int IdMedico { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly Hora { get; set; }
    public string Especialidad { get; set; } = string.Empty;
    public string Estado { get; set; } = "Pendiente";
}

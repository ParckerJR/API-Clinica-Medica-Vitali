using ClinicaVitali.DTOs;
using ClinicaVitali.Modelo;
using ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVitali.Controllers;

[ApiController]
[Route("api/pacientes")]
public class PacientesController : ControllerBase
{
    private readonly PacienteService pacientes;
    private readonly CitaService citas;

    public PacientesController(PacienteService pacientes, CitaService citas)
    {
        this.pacientes = pacientes;
        this.citas = citas;
    }

    [HttpGet]
    public ActionResult<List<Paciente>> Get()
    {
        return Ok(pacientes.ObtenerTodos());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Paciente> GetPorId(int id)
    {
        var paciente = pacientes.ObtenerPorId(id);
        if (paciente is null) return NotFound(new { mensaje = "No se encontró el paciente." });
        return Ok(paciente);
    }

    [HttpGet("cedula/{cedula}")]
    public ActionResult<Paciente> GetPorCedula(string cedula)
    {
        var paciente = pacientes.BuscarPorCedula(cedula);
        if (paciente is null) return NotFound(new { mensaje = "No se encontró un paciente con esa cédula." });
        return Ok(paciente);
    }

    [HttpPost]
    public ActionResult<Paciente> Post([FromBody] PacienteCrearDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Cedula) ||
            dto.FechaNacimiento == default || dto.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today) ||
            !GeneroValido(dto.Genero) || string.IsNullOrWhiteSpace(dto.Direccion) ||
            string.IsNullOrWhiteSpace(dto.Telefono) || !CorreoValido(dto.Correo) ||
            string.IsNullOrWhiteSpace(dto.EstadoClinico))
        {
            return BadRequest(new { mensaje = "Revise los datos obligatorios del paciente y el formato de correo, fecha y género." });
        }

        if (pacientes.ExisteCedula(dto.Cedula))
            return Conflict(new { mensaje = "Ya existe un paciente con esa cédula." });

        var nuevo = pacientes.Crear(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = nuevo.Id }, nuevo);
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] PacienteActualizarDto dto)
    {
        if (pacientes.ObtenerPorId(id) is null)
            return NotFound(new { mensaje = "No se encontró el paciente." });

        if (!TieneCambios(dto))
            return BadRequest(new { mensaje = "Envíe al menos un campo con un valor para actualizar." });

        if (dto.Nombre is not null && string.IsNullOrWhiteSpace(dto.Nombre) ||
            dto.Cedula is not null && string.IsNullOrWhiteSpace(dto.Cedula) ||
            dto.Genero is not null && !GeneroValido(dto.Genero) ||
            dto.Direccion is not null && string.IsNullOrWhiteSpace(dto.Direccion) ||
            dto.Telefono is not null && string.IsNullOrWhiteSpace(dto.Telefono) ||
            dto.Correo is not null && !CorreoValido(dto.Correo) ||
            dto.EstadoClinico is not null && string.IsNullOrWhiteSpace(dto.EstadoClinico) ||
            dto.FechaNacimiento.HasValue && (dto.FechaNacimiento.Value == default || dto.FechaNacimiento.Value > DateOnly.FromDateTime(DateTime.Today)))
        {
            return BadRequest(new { mensaje = "Uno o más campos enviados no tienen un valor válido." });
        }

        if (dto.Cedula is not null && pacientes.ExisteCedula(dto.Cedula, id))
            return Conflict(new { mensaje = "Ya existe otro paciente con esa cédula." });

        pacientes.Actualizar(id, dto);
        return Ok(new { mensaje = "Paciente actualizado correctamente. Solo se modificaron los campos enviados." });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (pacientes.ObtenerPorId(id) is null)
            return NotFound(new { mensaje = "No se encontró el paciente." });

        if (citas.TieneCitasPaciente(id))
            return Conflict(new { mensaje = "No se puede eliminar el paciente porque tiene citas registradas. Conserve el historial médico." });

        pacientes.Eliminar(id);
        return Ok(new { mensaje = "Paciente eliminado correctamente." });
    }

    private static bool GeneroValido(string? genero) =>
        new[] { "Masculino", "Femenino", "Otro" }.Contains(genero, StringComparer.OrdinalIgnoreCase);

    private static bool CorreoValido(string? correo) =>
        !string.IsNullOrWhiteSpace(correo) && System.Net.Mail.MailAddress.TryCreate(correo, out _);

    private static bool TieneCambios(PacienteActualizarDto dto) =>
        dto.Nombre is not null || dto.Cedula is not null || dto.FechaNacimiento.HasValue ||
        dto.Genero is not null || dto.Direccion is not null || dto.Telefono is not null ||
        dto.Correo is not null || dto.EstadoClinico is not null;
}

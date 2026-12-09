using ClinicaVitali.DTOs;
using ClinicaVitali.Modelo;
using ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVitali.Controllers;

[ApiController]
[Route("api/citas")]
public class CitasController : ControllerBase
{
    private readonly CitaService citas;
    private readonly PacienteService pacientes;
    private readonly MedicoService medicos;

    public CitasController(CitaService citas, PacienteService pacientes, MedicoService medicos)
    {
        this.citas = citas;
        this.pacientes = pacientes;
        this.medicos = medicos;
    }

    [HttpGet]
    public ActionResult<List<CitaMedica>> Get()
    {
        return Ok(citas.ObtenerTodos());
    }

    [HttpGet("{id:int}")]
    public ActionResult<CitaMedica> GetPorId(int id)
    {
        var cita = citas.ObtenerPorId(id);
        if (cita is null) return NotFound(new { mensaje = "No se encontró la cita médica." });
        return Ok(cita);
    }

    [HttpGet("paciente/{idPaciente:int}")]
    public ActionResult<List<CitaMedica>> GetPorPaciente(int idPaciente)
    {
        if (pacientes.ObtenerPorId(idPaciente) is null)
            return NotFound(new { mensaje = "No se encontró el paciente." });
        return Ok(citas.ObtenerPorPaciente(idPaciente));
    }

    [HttpPost]
    public ActionResult<CitaMedica> Post([FromBody] CitaCrearDto dto)
    {
        if (dto.IdPaciente <= 0 || dto.IdMedico <= 0 || dto.Fecha == default || !dto.Hora.HasValue ||
            string.IsNullOrWhiteSpace(dto.Especialidad) || !EstadoValido(dto.Estado))
        {
            return BadRequest(new { mensaje = "Revise los datos obligatorios de la cita." });
        }

        if (pacientes.ObtenerPorId(dto.IdPaciente) is null)
            return BadRequest(new { mensaje = "El paciente indicado no existe." });

        var medico = medicos.ObtenerPorId(dto.IdMedico);
        if (medico is null || !medico.Estado.Equals("Activo", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { mensaje = "El médico no existe o se encuentra inactivo." });

        var nueva = citas.Crear(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = nueva.Id }, nueva);
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] CitaActualizarDto dto)
    {
        if (citas.ObtenerPorId(id) is null)
            return NotFound(new { mensaje = "No se encontró la cita médica." });

        if (!TieneCambios(dto))
            return BadRequest(new { mensaje = "Envíe al menos un campo con un valor para actualizar." });

        if (dto.IdPaciente.HasValue && pacientes.ObtenerPorId(dto.IdPaciente.Value) is null)
            return BadRequest(new { mensaje = "El paciente indicado no existe." });

        if (dto.IdMedico.HasValue)
        {
            var medico = medicos.ObtenerPorId(dto.IdMedico.Value);
            if (medico is null || !medico.Estado.Equals("Activo", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { mensaje = "El médico no existe o se encuentra inactivo." });
        }

        if (dto.Fecha.HasValue && dto.Fecha.Value == default ||
            dto.Especialidad is not null && string.IsNullOrWhiteSpace(dto.Especialidad) ||
            dto.Estado is not null && !EstadoValido(dto.Estado))
        {
            return BadRequest(new { mensaje = "Uno o más campos enviados no tienen un valor válido." });
        }

        citas.Actualizar(id, dto);
        return Ok(new { mensaje = "Cita actualizada correctamente. Solo se modificaron los campos enviados." });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!citas.Cancelar(id))
            return NotFound(new { mensaje = "No se encontró la cita médica." });

        return Ok(new { mensaje = "Cita cancelada correctamente." });
    }

    private static bool EstadoValido(string? estado) =>
        new[] { "Confirmada", "Cancelada", "Pendiente" }.Contains(estado, StringComparer.OrdinalIgnoreCase);

    private static bool TieneCambios(CitaActualizarDto dto) =>
        dto.IdPaciente.HasValue || dto.IdMedico.HasValue || dto.Fecha.HasValue || dto.Hora.HasValue ||
        dto.Especialidad is not null || dto.Estado is not null;
}

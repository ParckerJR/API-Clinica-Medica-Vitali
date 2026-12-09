using ClinicaVitali.DTOs;
using ClinicaVitali.Modelo;
using ClinicaVitali.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVitali.Controllers;

[ApiController]
[Route("api/medicos")]
public class MedicosController : ControllerBase
{
    private readonly MedicoService medicos;

    public MedicosController(MedicoService medicos)
    {
        this.medicos = medicos;
    }

    [HttpGet]
    public ActionResult<List<Medico>> Get()
    {
        return Ok(medicos.ObtenerTodos());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Medico> GetPorId(int id)
    {
        var medico = medicos.ObtenerPorId(id);
        if (medico is null) return NotFound(new { mensaje = "No se encontró el médico." });
        return Ok(medico);
    }

    [HttpPost]
    public ActionResult<Medico> Post([FromBody] MedicoCrearDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.CedulaProfesional) ||
            string.IsNullOrWhiteSpace(dto.Especialidad) || string.IsNullOrWhiteSpace(dto.Telefono) ||
            !CorreoValido(dto.Correo) || string.IsNullOrWhiteSpace(dto.HorarioConsulta) || !EstadoValido(dto.Estado))
        {
            return BadRequest(new { mensaje = "Revise los campos obligatorios del médico, el correo y el estado." });
        }

        if (medicos.ExisteCedulaProfesional(dto.CedulaProfesional))
            return Conflict(new { mensaje = "Ya existe un médico con esa cédula profesional." });

        var nuevo = medicos.Crear(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = nuevo.Id }, nuevo);
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] MedicoActualizarDto dto)
    {
        if (medicos.ObtenerPorId(id) is null)
            return NotFound(new { mensaje = "No se encontró el médico." });

        if (!TieneCambios(dto))
            return BadRequest(new { mensaje = "Envíe al menos un campo con un valor para actualizar." });

        if (dto.Nombre is not null && string.IsNullOrWhiteSpace(dto.Nombre) ||
            dto.CedulaProfesional is not null && string.IsNullOrWhiteSpace(dto.CedulaProfesional) ||
            dto.Especialidad is not null && string.IsNullOrWhiteSpace(dto.Especialidad) ||
            dto.Telefono is not null && string.IsNullOrWhiteSpace(dto.Telefono) ||
            dto.Correo is not null && !CorreoValido(dto.Correo) ||
            dto.HorarioConsulta is not null && string.IsNullOrWhiteSpace(dto.HorarioConsulta) ||
            dto.Estado is not null && !EstadoValido(dto.Estado))
        {
            return BadRequest(new { mensaje = "Uno o más campos enviados no tienen un valor válido." });
        }

        if (dto.CedulaProfesional is not null && medicos.ExisteCedulaProfesional(dto.CedulaProfesional, id))
            return Conflict(new { mensaje = "Ya existe otro médico con esa cédula profesional." });

        medicos.Actualizar(id, dto);
        return Ok(new { mensaje = "Médico actualizado correctamente. Solo se modificaron los campos enviados." });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!medicos.Inactivar(id))
            return NotFound(new { mensaje = "No se encontró el médico." });

        return Ok(new { mensaje = "Médico inactivado correctamente." });
    }

    private static bool EstadoValido(string? estado) =>
        new[] { "Activo", "Inactivo" }.Contains(estado, StringComparer.OrdinalIgnoreCase);

    private static bool CorreoValido(string? correo) =>
        !string.IsNullOrWhiteSpace(correo) && System.Net.Mail.MailAddress.TryCreate(correo, out _);

    private static bool TieneCambios(MedicoActualizarDto dto) =>
        dto.Nombre is not null || dto.CedulaProfesional is not null || dto.Especialidad is not null ||
        dto.Telefono is not null || dto.Correo is not null || dto.HorarioConsulta is not null || dto.Estado is not null;
}

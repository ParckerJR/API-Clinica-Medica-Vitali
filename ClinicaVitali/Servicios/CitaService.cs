using ClinicaVitali.Data;
using ClinicaVitali.DTOs;
using ClinicaVitali.Modelo;

namespace ClinicaVitali.Servicios;

public class CitaService
{
    private readonly JsonFileStore<CitaMedica> store;
    private readonly List<CitaMedica> citas;
    private readonly object candado = new();

    public CitaService(JsonFileStore<CitaMedica> store)
    {
        this.store = store;
        citas = store.Leer();
    }

    public List<CitaMedica> ObtenerTodos()
    {
        lock (candado) return citas.ToList();
    }

    public CitaMedica? ObtenerPorId(int id)
    {
        lock (candado) return citas.FirstOrDefault(c => c.Id == id);
    }

    public List<CitaMedica> ObtenerPorPaciente(int idPaciente)
    {
        lock (candado) return citas.Where(c => c.IdPaciente == idPaciente).ToList();
    }

    public bool TieneCitasPaciente(int idPaciente)
    {
        lock (candado) return citas.Any(c => c.IdPaciente == idPaciente);
    }

    public CitaMedica Crear(CitaCrearDto dto)
    {
        lock (candado)
        {
            var cita = new CitaMedica
            {
                Id = citas.Count == 0 ? 1 : citas.Max(c => c.Id) + 1,
                IdPaciente = dto.IdPaciente,
                IdMedico = dto.IdMedico,
                Fecha = dto.Fecha,
                Hora = dto.Hora!.Value,
                Especialidad = dto.Especialidad.Trim(),
                Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Pendiente" : dto.Estado.Trim()
            };

            citas.Add(cita);
            store.Guardar(citas);
            return cita;
        }
    }

    public bool Actualizar(int id, CitaActualizarDto dto)
    {
        lock (candado)
        {
            var cita = citas.FirstOrDefault(c => c.Id == id);
            if (cita is null) return false;

            if (dto.IdPaciente.HasValue) cita.IdPaciente = dto.IdPaciente.Value;
            if (dto.IdMedico.HasValue) cita.IdMedico = dto.IdMedico.Value;
            if (dto.Fecha.HasValue) cita.Fecha = dto.Fecha.Value;
            if (dto.Hora.HasValue) cita.Hora = dto.Hora.Value;
            if (dto.Especialidad is not null) cita.Especialidad = dto.Especialidad.Trim();
            if (dto.Estado is not null) cita.Estado = dto.Estado.Trim();

            store.Guardar(citas);
            return true;
        }
    }

    public bool Cancelar(int id)
    {
        lock (candado)
        {
            var cita = citas.FirstOrDefault(c => c.Id == id);
            if (cita is null) return false;

            cita.Estado = "Cancelada";
            store.Guardar(citas);
            return true;
        }
    }
}

using ClinicaVitali.Data;
using ClinicaVitali.DTOs;
using ClinicaVitali.Modelo;

namespace ClinicaVitali.Servicios;

public class MedicoService
{
    private readonly JsonFileStore<Medico> store;
    private readonly List<Medico> medicos;
    private readonly object candado = new();

    public MedicoService(JsonFileStore<Medico> store)
    {
        this.store = store;
        medicos = store.Leer();
    }

    public List<Medico> ObtenerTodos()
    {
        lock (candado) return medicos.ToList();
    }

    public Medico? ObtenerPorId(int id)
    {
        lock (candado) return medicos.FirstOrDefault(m => m.Id == id);
    }

    public bool ExisteCedulaProfesional(string cedula, int? excluirId = null)
    {
        lock (candado)
            return medicos.Any(m => m.CedulaProfesional.Equals(cedula, StringComparison.OrdinalIgnoreCase) && m.Id != excluirId);
    }

    public Medico Crear(MedicoCrearDto dto)
    {
        lock (candado)
        {
            var medico = new Medico
            {
                Id = medicos.Count == 0 ? 1 : medicos.Max(m => m.Id) + 1,
                Nombre = dto.Nombre.Trim(),
                CedulaProfesional = dto.CedulaProfesional.Trim(),
                Especialidad = dto.Especialidad.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                HorarioConsulta = dto.HorarioConsulta.Trim(),
                Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Activo" : dto.Estado.Trim()
            };

            medicos.Add(medico);
            store.Guardar(medicos);
            return medico;
        }
    }

    public bool Actualizar(int id, MedicoActualizarDto dto)
    {
        lock (candado)
        {
            var medico = medicos.FirstOrDefault(m => m.Id == id);
            if (medico is null) return false;

            if (dto.Nombre is not null) medico.Nombre = dto.Nombre.Trim();
            if (dto.CedulaProfesional is not null) medico.CedulaProfesional = dto.CedulaProfesional.Trim();
            if (dto.Especialidad is not null) medico.Especialidad = dto.Especialidad.Trim();
            if (dto.Telefono is not null) medico.Telefono = dto.Telefono.Trim();
            if (dto.Correo is not null) medico.Correo = dto.Correo.Trim();
            if (dto.HorarioConsulta is not null) medico.HorarioConsulta = dto.HorarioConsulta.Trim();
            if (dto.Estado is not null) medico.Estado = dto.Estado.Trim();

            store.Guardar(medicos);
            return true;
        }
    }

    public bool Inactivar(int id)
    {
        lock (candado)
        {
            var medico = medicos.FirstOrDefault(m => m.Id == id);
            if (medico is null) return false;

            medico.Estado = "Inactivo";
            store.Guardar(medicos);
            return true;
        }
    }
}

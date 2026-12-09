using ClinicaVitali.Data;
using ClinicaVitali.DTOs;
using ClinicaVitali.Modelo;

namespace ClinicaVitali.Servicios;

public class PacienteService
{
    private readonly JsonFileStore<Paciente> store;
    private readonly List<Paciente> pacientes;
    private readonly object candado = new();

    public PacienteService(JsonFileStore<Paciente> store)
    {
        this.store = store;
        pacientes = store.Leer();
    }

    public List<Paciente> ObtenerTodos()
    {
        lock (candado) return pacientes.ToList();
    }

    public Paciente? ObtenerPorId(int id)
    {
        lock (candado) return pacientes.FirstOrDefault(p => p.Id == id);
    }

    public Paciente? BuscarPorCedula(string cedula)
    {
        lock (candado)
            return pacientes.FirstOrDefault(p => p.Cedula.Equals(cedula, StringComparison.OrdinalIgnoreCase));
    }

    public bool ExisteCedula(string cedula, int? excluirId = null)
    {
        lock (candado)
            return pacientes.Any(p => p.Cedula.Equals(cedula, StringComparison.OrdinalIgnoreCase) && p.Id != excluirId);
    }

    public Paciente Crear(PacienteCrearDto dto)
    {
        lock (candado)
        {
            var paciente = new Paciente
            {
                Id = pacientes.Count == 0 ? 1 : pacientes.Max(p => p.Id) + 1,
                Nombre = dto.Nombre.Trim(),
                Cedula = dto.Cedula.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                Genero = dto.Genero.Trim(),
                Direccion = dto.Direccion.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                EstadoClinico = dto.EstadoClinico.Trim(),
                FechaRegistro = DateTime.Now
            };

            pacientes.Add(paciente);
            store.Guardar(pacientes);
            return paciente;
        }
    }

    public bool Actualizar(int id, PacienteActualizarDto dto)
    {
        lock (candado)
        {
            var paciente = pacientes.FirstOrDefault(p => p.Id == id);
            if (paciente is null) return false;

            if (dto.Nombre is not null) paciente.Nombre = dto.Nombre.Trim();
            if (dto.Cedula is not null) paciente.Cedula = dto.Cedula.Trim();
            if (dto.FechaNacimiento.HasValue) paciente.FechaNacimiento = dto.FechaNacimiento.Value;
            if (dto.Genero is not null) paciente.Genero = dto.Genero.Trim();
            if (dto.Direccion is not null) paciente.Direccion = dto.Direccion.Trim();
            if (dto.Telefono is not null) paciente.Telefono = dto.Telefono.Trim();
            if (dto.Correo is not null) paciente.Correo = dto.Correo.Trim();
            if (dto.EstadoClinico is not null) paciente.EstadoClinico = dto.EstadoClinico.Trim();

            store.Guardar(pacientes);
            return true;
        }
    }

    public bool Eliminar(int id)
    {
        lock (candado)
        {
            var paciente = pacientes.FirstOrDefault(p => p.Id == id);
            if (paciente is null) return false;

            pacientes.Remove(paciente);
            store.Guardar(pacientes);
            return true;
        }
    }
}

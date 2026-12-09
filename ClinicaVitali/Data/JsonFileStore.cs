using System.Text.Json;

namespace ClinicaVitali.Data;

public class JsonFileStore<T> where T : class
{
    private readonly string rutaArchivo;
    private readonly object candado = new();
    private readonly JsonSerializerOptions opciones = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public JsonFileStore(string rutaArchivo)
    {
        this.rutaArchivo = rutaArchivo;
        Directory.CreateDirectory(Path.GetDirectoryName(rutaArchivo)!);

        if (!File.Exists(rutaArchivo))
            File.WriteAllText(rutaArchivo, "[]");
    }

    public List<T> Leer()
    {
        lock (candado)
        {
            var json = File.ReadAllText(rutaArchivo);
            return JsonSerializer.Deserialize<List<T>>(json, opciones) ?? new List<T>();
        }
    }

    public void Guardar(List<T> datos)
    {
        lock (candado)
        {
            var json = JsonSerializer.Serialize(datos, opciones);
            File.WriteAllText(rutaArchivo, json);
        }
    }
}

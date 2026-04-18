using System.Text.Json;

public static class PersistenciaJson
{
    public static void Guardar(string archivo, Hotel hotel)
    {
        var opciones = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(hotel, opciones);
        File.WriteAllText(archivo, json);
    }

    public static Hotel Cargar(string archivo)
    {
        if (!File.Exists(archivo))
            return new Hotel();

        string json = File.ReadAllText(archivo);

        if (string.IsNullOrWhiteSpace(json))
            return new Hotel();

        return JsonSerializer.Deserialize<Hotel>(json) ?? new Hotel();
    }
}
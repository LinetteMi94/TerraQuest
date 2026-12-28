using TerraQuest.Models.JsonModels;
using System.Text.Json;

namespace TerraQuest.Data;

/// <summary>
/// Предоставляет методы для загрузки данных из JSON-файлов.
/// </summary>
public static class JsonLoader
{
    
    /// <summary>
    /// Загружает список стран из JSON-файла.
    /// </summary>
    /// <returns>Список стран в формате CountryJson.</returns>
    public static List<CountryJson> LoadCountries()
    {
        var options = new JsonSerializerOptions 
        {
            PropertyNameCaseInsensitive = true
        };
        var json = File.ReadAllText("DataFiles/Countries.json");
        var countries = JsonSerializer.Deserialize<List<CountryJson>>(json, options);
        return countries ?? [];
    }
}
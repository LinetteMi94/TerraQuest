namespace TerraQuest.Models.JsonModels;

/// <summary>
/// Определяет базовую структуру JSON-представления языка.
/// </summary>
public abstract class LanguageJson
{
    public string Name { get; set; }
    public int? SinceYear { get; set; }
    public bool IsOfficial { get; set; }
}
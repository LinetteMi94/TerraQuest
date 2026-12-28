namespace TerraQuest.Models;

/// <summary>
/// Представляет язык с его названием.
/// </summary>
public class Language(string name)
{
    public int Id { get; internal set; }
    public string Name { get; internal set; } = name;
}
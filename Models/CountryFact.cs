using System.Text.Json.Serialization;

namespace TerraQuest.Models;

/// <summary>
/// Представляет интересный факт о стране.
/// </summary>
public class CountryFact
{
    public int Id { get; set; }
    public string Text { get; set; }
    public int CountryId { get; set; }
    
    [JsonIgnore]
    public Country Country { get; internal set; }
}
using System.ComponentModel;

namespace TerraQuest.Models;

/// <summary>
/// Географические регионы мира.
/// </summary>
public enum Region
{
    [Description("Европа")] Europe,
    [Description("Северная Америка")] NorthAmerica,
    [Description("Южная Америка")] SouthAmerica,
    [Description("Австралия и Океания")] AustraliaAndOceania,
    [Description("Африка")] Africa,
    [Description("Азия")] Asia,
    [Description("Антарктида")] Antarctica,
    [Description("Все регионы")] All
}
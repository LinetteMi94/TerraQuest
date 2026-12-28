using System.Data;
using TerraQuest.Models.JsonModels;
using TerraQuest.Models;
using System.Text.Json;

namespace TerraQuest.Data;

/// <summary>
/// Инициализирует базу данных начальными данными.
/// </summary>
public class DbInitializer
{
    private int _lastCountryId;
    private int _lastLanguageId;
    
    /// <summary>
    /// Выполняет инициализацию базы данных.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public void Initialize(TerraQuestContext context)
    {
        if (context.Countries.Any()) return;
        SeedData(context, JsonLoader.LoadCountries());
        context.SaveChanges();
    }

    /// <summary>
    /// Заполняет базу данных данными о странах и связанных с ними сущностях.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    /// <param name="countriesJson">Список стран, загруженных из JSON-файла.</param>
    private void SeedData(TerraQuestContext context, List<CountryJson> countriesJson)
    {
        var counter = 1;
        foreach (var countryJson in countriesJson)
        {
            var country = new Country(++_lastCountryId, countryJson.Name, countryJson.Capital,
                countryJson.FlagPath, countryJson.Currency, countryJson.Population, countryJson.Area,
                countryJson.Region);
            context.Countries.Add(country);
            foreach (var factJson in countryJson.InterestingFacts)
            {
                var countryFact = new CountryFact {Id = counter++, Text = factJson, Country = country};
                context.CountryFacts.Add(countryFact);
            }
            foreach (var languageJson in countryJson.Languages)
            {
                var language = GetOrCreateLanguage(context, languageJson.Name);
                var countryLanguage = new CountryLanguage
                {
                    Country = country,
                    Language = language,
                    SinceYear = languageJson.SinceYear,
                    IsOfficial = languageJson.IsOfficial
                };
                context.CountryLanguages.Add(countryLanguage);
            }
        }
    }
    
    /// <summary>
    /// Находит язык в базе данных или создаёт новую запись, если язык отсутствует.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    /// <param name="languageName">Название языка.</param>
    /// <returns>Найденный или созданный язык.</returns>
    private Language GetOrCreateLanguage(TerraQuestContext context, string languageName)
    {
        Language? language = context.Languages.Local.FirstOrDefault(lang => lang.Name == languageName);
        if (language != null) return language;
        language = new Language(languageName);
        language.Id = ++_lastLanguageId;
        context.Languages.Add(language);
        return language;
    }
}
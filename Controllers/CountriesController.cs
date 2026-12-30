using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TerraQuest.Data;
using TerraQuest.Models;

namespace TerraQuest.Controllers;

/// <summary>
/// Предоставляет API-методы для получения и поиска информации о странах.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CountriesController(TerraQuestContext context) : ControllerBase
{
    /// <summary>
    /// Получает список всех стран.
    /// </summary>
    /// <returns>Список стран.</returns>
    [HttpGet]
    public IActionResult GetAllCountries()
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).ToList();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает случайную страну.
    /// </summary>
    /// <returns>Случайная страна.</returns>
    [HttpGet("country")]
    public IActionResult GetRandomCountry()
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .ToList();
        var country = countries[new Random().Next(countries.Count)];
        return Ok(country);
    }
    
    /// <summary>
    /// Получает список стран с численностью населения в указанном диапазоне.
    /// </summary>
    /// <param name="min">Минимальная численность населения.</param>
    /// <param name="max">Максимальная численность населения.</param>
    /// <returns>Список стран, численность населения которых находится в заданном диапазоне,
    /// отсортированный по возрастанию численности населения.</returns>
    [HttpGet("population")]
    public IActionResult GetCountriesByPopulationRange(int min, int max)
    {
        var countries = context.Countries
            .Where(x => x.Population >= min && x.Population <= max)
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .OrderBy(x => x.Population).ToList();
        if (!countries.Any()) return NotFound();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает список крупнейших стран по площади территории.
    /// </summary>
    /// <param name="count">Количество стран в результате.</param>
    /// <returns>Список стран, отсортированных по убыванию площади территории.</returns>
    [HttpGet("largest")]
    public IActionResult GetLargestCountries(int count)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .OrderByDescending(x => x.Area)
            .Take(count).ToList();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает список наименьших стран по площади территории.
    /// </summary>
    /// <param name="count">Количество стран в результате.</param>
    /// <returns>Список стран, отсортированных по возрастанию площади территории.</returns>
    [HttpGet("smallest")]
    public IActionResult GetSmallestCountries(int count)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .OrderBy(x => x.Area)
            .Take(count).ToList();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает список самых населённых стран.
    /// </summary>
    /// <param name="count">Количество стран в результате.</param>
    /// <returns>Список стран, отсортированных по убыванию численности населения.</returns>
    [HttpGet("most-populated")]
    public IActionResult GetMostPopulatedCountries(int count)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .OrderByDescending(x => x.Population)
            .Take(count).ToList();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает список самых малонаселённых стран.
    /// </summary>
    /// <param name="count">Количество стран в результате.</param>
    /// <returns>Список стран, отсортированных по возрастанию численности населения.</returns>
    [HttpGet("least-populated")]
    public IActionResult GetLeastPopulatedCountries(int count)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .OrderBy(x => x.Population)
            .Take(count).ToList();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает список стран с площадью территории в указанном диапазоне.
    /// </summary>
    /// <param name="min">Минимальная площадь территории.</param>
    /// <param name="max">Максимальная площадь территории.</param>
    /// <returns>Список стран, площадь которых находится в заданном диапазоне,
    /// отсортированный по площади.</returns>
    [HttpGet("area")]
    public IActionResult GetCountriesByAreaRange(int min, int max)
    {
        var countries = context.Countries
            .Where(x => x.Area >= min && x.Area <= max)
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .OrderBy(x => x.Area).ToList();
        if (!countries.Any()) return NotFound();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает страну по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор страны.</param>
    /// <returns>Найденная страна или ответ с ошибкой, если страна не найдена.</returns>
    [HttpGet("{id}")]
    public IActionResult GetCountryById(int id)
    {
        var country = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language)
            .FirstOrDefault(x => x.Id == id);
        if (country == null)
        {
            return NotFound();
        }
        return Ok(country);
    }
    
    /// <summary>
    /// Получает список стран указанного географического региона.
    /// </summary>
    /// <param name="region">Название географического региона.</param>
    /// <returns>Список стран региона или ответ с ошибкой при некорректном названии региона.</returns>
    [HttpGet("region/{region}")]
    public IActionResult GetCountriesByRegion(string region)
    {
        if (!TryParseRegion(region, out Region userRegion)) return NotFound();
        var countries = context.Countries.Where(x => x.Region == userRegion)
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).ToList();
        if (!countries.Any()) return NotFound();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает количество стран указанного географического региона.
    /// </summary>
    /// <param name="region">Название географического региона.</param>
    /// <returns>Количество стран региона или ответ с ошибкой при некорректном названии региона.</returns>
    [HttpGet("region/{region}/count")]
    public IActionResult GetCountryCountByRegion(string region)
    {
        if (!TryParseRegion(region, out Region userRegion)) return NotFound();
        var countries = context.Countries.Where(x => x.Region == userRegion)
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language);
        if (!countries.Any()) return NotFound();
        return Ok(countries.Count());
    }
    
    /// <summary>
    /// Получает список стран, в которых используется указанный язык.
    /// </summary>
    /// <param name="language">Название языка для поиска.</param>
    /// <returns>Список стран, в которых используется указанный язык.</returns>
    [HttpGet("language/{language}")]
    public IActionResult GetCountriesByLanguage(string language)
    {
        var countries = context.Countries
            .Where(country => country.CountryLanguages
                .Any(cl => cl.Language.Name == language))
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).ToList();
        if (!countries.Any()) return NotFound();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает список стран, использующих указанную валюту.
    /// </summary>
    /// <param name="currency">Название валюты для поиска.</param>
    /// <returns>Список стран, использующих указанную валюту.</returns>
    [HttpGet("currency/{currency}")]
    public IActionResult GetCountriesByCurrency(string currency)
    {
        var countries = context.Countries
            .Where(country => country.Currency == currency)
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).ToList();
        if (!countries.Any()) return NotFound();
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает количество стран, в которых используется указанный язык.
    /// </summary>
    /// <param name="language">Название языка для поиска.</param>
    /// <returns>Количество стран, в которых используется указанный язык.</returns>
    [HttpGet("language/{language}/count")]
    public IActionResult GetCountryCountByLanguage(string language)
    {
        var countries = context.Countries
            .Where(country => country.CountryLanguages
                .Any(cl => cl.Language.Name == language))
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language);
        if (!countries.Any()) return NotFound();
        return Ok(countries.Count());
    }
    
    /// <summary>
    /// Получает количество стран, в которых используется указанная валюта.
    /// </summary>
    /// <param name="currency">Название валюты для поиска.</param>
    /// <returns>Количество стран, в которых используется указанная валюта.</returns>
    [HttpGet("currency/{currency}/count")]
    public IActionResult GetCountryCountByCurrency(string currency)
    {
        var countries = context.Countries
            .Where(country => country.Currency == currency)
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language);
        if (!countries.Any()) return NotFound();
        return Ok(countries.Count());
    }
    
    /// <summary>
    /// Выполняет поиск стран по названию столицы.
    /// </summary>
    /// <param name="name">Название столицы или его часть.</param>
    /// <returns>Список стран, соответствующих поисковому запросу.</returns>
    [HttpGet("capital")]
    public IActionResult SearchCountriesByCapital(string name)
    {
        var countries = context.Countries.AsEnumerable().Where(x => x.Capital.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!countries.Any())
        {
            return NotFound();
        }
        return Ok(countries);
    }
    
    /// <summary>
    /// Выполняет поиск стран по названию.
    /// </summary>
    /// <param name="name">Название страны или его часть.</param>
    /// <returns>Список стран, соответствующих поисковому запросу.</returns>
    [HttpGet("search")]
    public IActionResult SearchCountries(string name)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).AsEnumerable()
            .Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!countries.Any())
        {
            return NotFound();
        }
        return Ok(countries);
    }

    /// <summary>
    /// Получает страны, столицы которых начинаются с указанной буквы.
    /// </summary>
    /// <param name="letter">Первая буква названия столицы.</param>
    /// <returns>Список стран, соответствующих поисковому запросу.</returns>
    [HttpGet("capital/letter/{letter}")]
    public IActionResult GetCountriesByCapitalInitial(char letter)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).AsEnumerable()
            .Where(x => x.Capital.ToUpper()[0] == char.ToUpper(letter)).ToList();
        if (!countries.Any())
        {
            return NotFound();
        }
        return Ok(countries);
    }
    
    /// <summary>
    /// Получает страны, которые начинаются с указанной буквы.
    /// </summary>
    /// <param name="letter">Первая буква названия страны.</param>
    /// <returns>Список стран, соответствующих поисковому запросу.</returns>
    [HttpGet("letter/{letter}")]
    public IActionResult GetCountriesByNameInitial(char letter)
    {
        var countries = context.Countries
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).AsEnumerable()
            .Where(x => x.Name.ToUpper()[0] == char.ToUpper(letter)).ToList();
        if (!countries.Any())
        {
            return NotFound();
        }
        return Ok(countries);
    }
    
    /// <summary>
    /// Проверяет корректность названия региона и преобразует его в значение перечисления Region.
    /// </summary>
    /// <param name="region">Название региона для проверки.</param>
    /// <param name="result">Результат преобразования в Region.</param>
    /// <returns>true, если название региона распознано; иначе false.</returns>
    private bool TryParseRegion(string region, out Region result)
    {
        foreach (Region item in Enum.GetValues<Region>())
        {
            var field = typeof(Region).GetField(item.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

            if (attribute?.Description.Equals(region, StringComparison.OrdinalIgnoreCase) != true) continue;
            result = item;
            return true;
        }
        result = default;
        return false;
    }
}
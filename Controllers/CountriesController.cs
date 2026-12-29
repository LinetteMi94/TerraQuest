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
    /// Получает количество стран, в которых используется указанный язык.
    /// </summary>
    /// <param name="language">Название языка для поиска.</param>
    /// <returns>Количество стран, в которых используется указанный язык.</returns>
    [HttpGet("language/{language}/count")]
    public IActionResult GetCountryCountByLanguage(string language)
    {
        var count = context.Countries
            .Where(country => country.CountryLanguages
                .Any(cl => cl.Language.Name == language))
            .Include(x => x.InterestingFacts)
            .Include(x => x.CountryLanguages)
            .ThenInclude(x => x.Language).Count();
        if (count == 0) return NotFound();
        return Ok(count);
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
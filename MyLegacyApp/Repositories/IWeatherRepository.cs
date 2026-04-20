using System.Collections.Generic;
using MyLegacyApp.Models;

namespace MyLegacyApp.Repositories
{
    /// <summary>
    /// Repository interface for weather data access.
    /// </summary>
    public interface IWeatherRepository
    {
        /// <summary>
        /// Returns all available cities.
        /// </summary>
        IEnumerable<City> GetCities();

        /// <summary>
        /// Returns a city by its identifier including forecasts.
        /// </summary>
        City GetCityById(string id);
    }
}

using System.Linq;
using MyLegacyApp.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;


namespace MyLegacyApp.Controllers
{
    /// <summary>
    /// Weather API controller.
    /// </summary>
    /// <remarks>
    /// Provides endpoints to list available cities and to retrieve forecast data for a given city id.
    /// Usage examples:
    ///
    /// GET list of cities:
    /// curl -s http://localhost:port/api/weather/cities
    ///
    /// Sample response (JSON):
    /// [
    ///   { "Id": "nyc", "Name": "New York", "State": "NY", "Latitude": 40.7128, "Longitude": -74.0060 },
    ///   { "Id": "la",  "Name": "Los Angeles", "State": "CA", "Latitude": 34.0522, "Longitude": -118.2437 }
    /// ]
    ///
    /// GET forecast for a city:
    /// curl -s http://localhost:port/api/weather/forecast/nyc
    ///
    /// Sample response (JSON):
    /// [
    ///   { "Date": "2026-01-28", "Summary": "Cloudy", "TemperatureC": 2 },
    ///   { "Date": "2026-01-29", "Summary": "Sunny",  "TemperatureC": 5 }
    /// ]
    /// </remarks>
    [Route("api/weather")]
    [ApiController]
    [Route("[controller]")]
    public class WeatherController :ControllerBase    {
        private readonly IWeatherRepository _repo;

        /// <summary>
        /// Creates a new instance of the WeatherController.
        /// The controller uses the LocalDB-backed repository by default.
        /// </summary>
        public WeatherController(Microsoft.AspNetCore.Hosting.IWebHostEnvironment env)
        {
            _repo = new LocalDbWeatherRepository(env);
        }

        /// <summary>
        /// Returns the list of supported cities where forecasts are available.
        /// </summary>
        /// <returns>Array of city objects containing Id, Name, State, Latitude, and Longitude.</returns>
        /// <example>
        /// GET /api/weather/cities
        /// </example>
        [HttpGet]
        [Route("cities")]
        public IActionResult Cities()
        {
            var cities = _repo.GetCities();
            return Ok(cities);
        }

        /// <summary>
        /// Returns the weather forecast for a specific city id.
        /// </summary>
        /// <param name="id">City id (case-sensitive string identifier)</param>
        /// <returns>Array of forecast entries for the requested city or 404 if not found.</returns>
        /// <example>
        /// GET /api/weather/forecast/nyc
        /// </example>
        [HttpGet]
        [Route("forecast/{id}")]
        public IActionResult Forecast(string id)
        {
            var city = _repo.GetCityById(id);
            if (city == null) return NotFound();
            return Ok(city.Forecasts);
        }
    }
}

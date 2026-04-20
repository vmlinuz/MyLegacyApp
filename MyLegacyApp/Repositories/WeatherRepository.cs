using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using MyLegacyApp.Models;
using Newtonsoft.Json;

namespace MyLegacyApp.Repositories
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly string _dbPath;
        private readonly object _lock = new object();

        public WeatherRepository(IWebHostEnvironment env)
        {
            _dbPath = Path.Combine(env.ContentRootPath, "App_Data", "weather.json");
        }

        private List<City> Load()
        {
            lock (_lock)
            {
                if (!File.Exists(_dbPath)) return new List<City>();
                var json = File.ReadAllText(_dbPath);
                return JsonConvert.DeserializeObject<List<City>>(json) ?? new List<City>();
            }
        }

        public IEnumerable<City> GetCities()
        {
            return Load().Select(c => new City
            {
                Id = c.Id,
                Name = c.Name,
                State = c.State,
                Latitude = c.Latitude,
                Longitude = c.Longitude
            });
        }

        public City GetCityById(string id)
        {
            return Load().FirstOrDefault(c => c.Id == id);
        }
    }
}

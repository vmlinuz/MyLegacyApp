using System.Collections.Generic;

namespace MyLegacyApp.Models
{
    /// <summary>
    /// Represents a city where weather forecasts are available.
    /// </summary>
    public class City
    {
        /// <summary>
        /// City identifier used in API routes. Examples: "nyc", "la".
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Human readable city name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// State or region code (if applicable).
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Latitude coordinate.
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate.
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Forecast entries for the city. This property is populated when requesting a single city by id.
        /// </summary>
        public List<Forecast> Forecasts { get; set; }
    }
}

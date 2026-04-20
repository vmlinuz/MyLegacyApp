using System;

namespace MyLegacyApp.Models
{
    /// <summary>
    /// Represents a single-day forecast entry.
    /// </summary>
    public class Forecast
    {
        /// <summary>
        /// Date of the forecast in ISO format (yyyy-MM-dd).
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Short text summary of the weather (e.g., "Sunny", "Cloudy").
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Temperature in degrees Celsius.
        /// </summary>
        public int TemperatureC { get; set; }
    }
}

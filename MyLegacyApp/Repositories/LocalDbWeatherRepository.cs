using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using MyLegacyApp.Models;
using Microsoft.Data.SqlClient;


namespace MyLegacyApp.Repositories
{
    public class LocalDbWeatherRepository : IWeatherRepository
    {
        private readonly string _dbFilePath;
        private readonly string _attachConnectionString;
        private readonly string _masterConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Integrated Security=True;";

        public LocalDbWeatherRepository(IWebHostEnvironment env)
        {
            _dbFilePath = Path.Combine(env.ContentRootPath, "App_Data", "weather.mdf");
            _attachConnectionString = $"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={_dbFilePath};Integrated Security=True;Connect Timeout=30;";
            EnsureDatabase();
        }

        private void EnsureDatabase()
        {
            // If file doesn't exist, create the database file and seed data
            if (File.Exists(_dbFilePath)) return;

            // Ensure App_Data directory exists
            var dir = Path.GetDirectoryName(_dbFilePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            // Create the database using master connection
            using (var conn = new SqlConnection(_masterConnectionString))
            {
                conn.Open();
                var createDbCmd = $"CREATE DATABASE [WeatherDb] ON (NAME = N'WeatherDb', FILENAME = '{_dbFilePath.Replace("'","''")}')";
                using (var cmd = new SqlCommand(createDbCmd, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Create tables and seed data
            using (var conn = new SqlConnection(_attachConnectionString))
            {
                conn.Open();

                var createCities = @"IF OBJECT_ID('dbo.Cities', 'U') IS NULL
BEGIN
CREATE TABLE dbo.Cities(
    Id NVARCHAR(50) NOT NULL PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    State NVARCHAR(50) NULL,
    Latitude FLOAT NULL,
    Longitude FLOAT NULL
)
END";
                using (var cmd = new SqlCommand(createCities, conn)) cmd.ExecuteNonQuery();

                var createForecasts = @"IF OBJECT_ID('dbo.Forecasts', 'U') IS NULL
BEGIN
CREATE TABLE dbo.Forecasts(
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CityId NVARCHAR(50) NOT NULL,
    [Date] NVARCHAR(50) NULL,
    Summary NVARCHAR(200) NULL,
    TemperatureC INT NULL,
    CONSTRAINT FK_Forecasts_Cities FOREIGN KEY(CityId) REFERENCES dbo.Cities(Id)
)
END";
                using (var cmd = new SqlCommand(createForecasts, conn)) cmd.ExecuteNonQuery();

                // Seed data if not present
                var checkCities = "SELECT COUNT(1) FROM dbo.Cities";
                using (var cmd = new SqlCommand(checkCities, conn))
                {
                    var count = (int)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        // Insert cities
                        var insertCity = "INSERT INTO dbo.Cities(Id, Name, State, Latitude, Longitude) VALUES (@Id, @Name, @State, @Lat, @Lon)";
                        using (var cmdIns = new SqlCommand(insertCity, conn))
                        {
                            cmdIns.Parameters.Add(new SqlParameter("@Id", SqlDbType.NVarChar));
                            cmdIns.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar));
                            cmdIns.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar));
                            cmdIns.Parameters.Add(new SqlParameter("@Lat", SqlDbType.Float));
                            cmdIns.Parameters.Add(new SqlParameter("@Lon", SqlDbType.Float));

                            // Existing cities
                            cmdIns.Parameters["@Id"].Value = "nyc";
                            cmdIns.Parameters["@Name"].Value = "New York";
                            cmdIns.Parameters["@State"].Value = "NY";
                            cmdIns.Parameters["@Lat"].Value = 40.7128;
                            cmdIns.Parameters["@Lon"].Value = -74.0060;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "la";
                            cmdIns.Parameters["@Name"].Value = "Los Angeles";
                            cmdIns.Parameters["@State"].Value = "CA";
                            cmdIns.Parameters["@Lat"].Value = 34.0522;
                            cmdIns.Parameters["@Lon"].Value = -118.2437;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "chi";
                            cmdIns.Parameters["@Name"].Value = "Chicago";
                            cmdIns.Parameters["@State"].Value = "IL";
                            cmdIns.Parameters["@Lat"].Value = 41.8781;
                            cmdIns.Parameters["@Lon"].Value = -87.6298;
                            cmdIns.ExecuteNonQuery();

                            // Additional major US cities
                            cmdIns.Parameters["@Id"].Value = "hou";
                            cmdIns.Parameters["@Name"].Value = "Houston";
                            cmdIns.Parameters["@State"].Value = "TX";
                            cmdIns.Parameters["@Lat"].Value = 29.7604;
                            cmdIns.Parameters["@Lon"].Value = -95.3698;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "phx";
                            cmdIns.Parameters["@Name"].Value = "Phoenix";
                            cmdIns.Parameters["@State"].Value = "AZ";
                            cmdIns.Parameters["@Lat"].Value = 33.4484;
                            cmdIns.Parameters["@Lon"].Value = -112.0740;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "phi";
                            cmdIns.Parameters["@Name"].Value = "Philadelphia";
                            cmdIns.Parameters["@State"].Value = "PA";
                            cmdIns.Parameters["@Lat"].Value = 39.9526;
                            cmdIns.Parameters["@Lon"].Value = -75.1652;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "sa";
                            cmdIns.Parameters["@Name"].Value = "San Antonio";
                            cmdIns.Parameters["@State"].Value = "TX";
                            cmdIns.Parameters["@Lat"].Value = 29.4241;
                            cmdIns.Parameters["@Lon"].Value = -98.4936;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "sd";
                            cmdIns.Parameters["@Name"].Value = "San Diego";
                            cmdIns.Parameters["@State"].Value = "CA";
                            cmdIns.Parameters["@Lat"].Value = 32.7157;
                            cmdIns.Parameters["@Lon"].Value = -117.1611;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "dal";
                            cmdIns.Parameters["@Name"].Value = "Dallas";
                            cmdIns.Parameters["@State"].Value = "TX";
                            cmdIns.Parameters["@Lat"].Value = 32.7767;
                            cmdIns.Parameters["@Lon"].Value = -96.7970;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "sj";
                            cmdIns.Parameters["@Name"].Value = "San Jose";
                            cmdIns.Parameters["@State"].Value = "CA";
                            cmdIns.Parameters["@Lat"].Value = 37.3382;
                            cmdIns.Parameters["@Lon"].Value = -121.8863;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "aus";
                            cmdIns.Parameters["@Name"].Value = "Austin";
                            cmdIns.Parameters["@State"].Value = "TX";
                            cmdIns.Parameters["@Lat"].Value = 30.2672;
                            cmdIns.Parameters["@Lon"].Value = -97.7431;
                            cmdIns.ExecuteNonQuery();

                            cmdIns.Parameters["@Id"].Value = "jax";
                            cmdIns.Parameters["@Name"].Value = "Jacksonville";
                            cmdIns.Parameters["@State"].Value = "FL";
                            cmdIns.Parameters["@Lat"].Value = 30.3322;
                            cmdIns.Parameters["@Lon"].Value = -81.6557;
                            cmdIns.ExecuteNonQuery();

                        }

                        // Insert forecasts
                        var insertForecast = "INSERT INTO dbo.Forecasts(CityId, [Date], Summary, TemperatureC) VALUES (@CityId, @Date, @Summary, @Temp)";
                        using (var cmdF = new SqlCommand(insertForecast, conn))
                        {
                            cmdF.Parameters.Add(new SqlParameter("@CityId", SqlDbType.NVarChar));
                            cmdF.Parameters.Add(new SqlParameter("@Date", SqlDbType.NVarChar));
                            cmdF.Parameters.Add(new SqlParameter("@Summary", SqlDbType.NVarChar));
                            cmdF.Parameters.Add(new SqlParameter("@Temp", SqlDbType.Int));

                            cmdF.Parameters["@CityId"].Value = "nyc";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Cloudy";
                            cmdF.Parameters["@Temp"].Value = 2;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "nyc";
                            cmdF.Parameters["@Date"].Value = "2026-01-29";
                            cmdF.Parameters["@Summary"].Value = "Sunny";
                            cmdF.Parameters["@Temp"].Value = 5;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "la";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Sunny";
                            cmdF.Parameters["@Temp"].Value = 18;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "la";
                            cmdF.Parameters["@Date"].Value = "2026-01-29";
                            cmdF.Parameters["@Summary"].Value = "Sunny";
                            cmdF.Parameters["@Temp"].Value = 19;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "chi";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Snow";
                            cmdF.Parameters["@Temp"].Value = -5;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "chi";
                            cmdF.Parameters["@Date"].Value = "2026-01-29";
                            cmdF.Parameters["@Summary"].Value = "Cloudy";
                            cmdF.Parameters["@Temp"].Value = -2;
                            cmdF.ExecuteNonQuery();

                            // Forecasts for additional cities
                            cmdF.Parameters["@CityId"].Value = "hou";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Rain";
                            cmdF.Parameters["@Temp"].Value = 10;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "phx";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Sunny";
                            cmdF.Parameters["@Temp"].Value = 20;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "phi";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Windy";
                            cmdF.Parameters["@Temp"].Value = 4;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "sa";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Cloudy";
                            cmdF.Parameters["@Temp"].Value = 12;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "sd";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Sunny";
                            cmdF.Parameters["@Temp"].Value = 17;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "dal";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Partly Cloudy";
                            cmdF.Parameters["@Temp"].Value = 8;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "sj";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Fog";
                            cmdF.Parameters["@Temp"].Value = 11;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "aus";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Clear";
                            cmdF.Parameters["@Temp"].Value = 13;
                            cmdF.ExecuteNonQuery();

                            cmdF.Parameters["@CityId"].Value = "jax";
                            cmdF.Parameters["@Date"].Value = "2026-01-28";
                            cmdF.Parameters["@Summary"].Value = "Humid";
                            cmdF.Parameters["@Temp"].Value = 14;
                            cmdF.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public IEnumerable<City> GetCities()
        {
            var list = new List<City>();
            using (var conn = new SqlConnection(_attachConnectionString))
            {
                conn.Open();
                var sql = "SELECT Id, Name, State, Latitude, Longitude FROM dbo.Cities";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new City
                        {
                            Id = reader.GetString(0),
                            Name = reader.GetString(1),
                            State = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Latitude = reader.IsDBNull(3) ? 0 : reader.GetDouble(3),
                            Longitude = reader.IsDBNull(4) ? 0 : reader.GetDouble(4)
                        });
                    }
                }
            }
            return list;
        }

        public City GetCityById(string id)
        {
            City city = null;
            using (var conn = new SqlConnection(_attachConnectionString))
            {
                conn.Open();
                var sql = "SELECT Id, Name, State, Latitude, Longitude FROM dbo.Cities WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            city = new City
                            {
                                Id = reader.GetString(0),
                                Name = reader.GetString(1),
                                State = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Latitude = reader.IsDBNull(3) ? 0 : reader.GetDouble(3),
                                Longitude = reader.IsDBNull(4) ? 0 : reader.GetDouble(4),
                                Forecasts = new List<Forecast>()
                            };
                        }
                    }
                }

                if (city != null)
                {
                    var fsql = "SELECT [Date], Summary, TemperatureC FROM dbo.Forecasts WHERE CityId = @Id ORDER BY Id";
                    using (var fcmd = new SqlCommand(fsql, conn))
                    {
                        fcmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = fcmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                city.Forecasts.Add(new Forecast
                                {
                                    Date = reader.IsDBNull(0) ? null : reader.GetString(0),
                                    Summary = reader.IsDBNull(1) ? null : reader.GetString(1),
                                    TemperatureC = reader.IsDBNull(2) ? 0 : reader.GetInt32(2)
                                });
                            }
                        }
                    }
                }
            }
            return city;
        }
    }
}

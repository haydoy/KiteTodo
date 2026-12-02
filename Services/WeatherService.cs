using System.Globalization;
using System.Text.Json.Serialization;
using KiteTodo.Models;
using Microsoft.Extensions.Options;

namespace KiteTodo.Services;

/// <summary>
/// Gets current weather from Open-Meteo (free, no API key needed).
/// Docs: https://open-meteo.com/en/docs
/// </summary>
public class WeatherService
{
    private readonly HttpClient _http;
    private readonly AppSettings _settings;

    public WeatherService(HttpClient http, IOptions<AppSettings> options)
    {
        _http = http;
        _settings = options.Value;
    }

    public async Task<WeatherInfo> GetCurrentAsync(CancellationToken ct = default)
    {
        // InvariantCulture makes sure we send "55.66" and not "55,66" on European PCs
        var lat = _settings.Latitude.ToString(CultureInfo.InvariantCulture);
        var lon = _settings.Longitude.ToString(CultureInfo.InvariantCulture);

        var url = "https://api.open-meteo.com/v1/forecast" +
                  $"?latitude={lat}&longitude={lon}" +
                  "&current=temperature_2m,apparent_temperature,relative_humidity_2m," +
                  "weather_code,wind_speed_10m,wind_direction_10m,wind_gusts_10m" +
                  "&wind_speed_unit=ms" +   // wind in m/s
                  "&timezone=auto";

        var response = await _http.GetFromJsonAsync<OpenMeteoResponse>(url, ct)
                       ?? throw new InvalidOperationException("Empty response from Open-Meteo.");
        var c = response.Current
                ?? throw new InvalidOperationException("Open-Meteo returned no current weather.");

        var (text, icon) = DisplayHelpers.DescribeWeatherCode(c.WeatherCode);

        return new WeatherInfo
        {
            LocationName = _settings.LocationName,
            ObservedAt = DateTime.TryParse(c.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)
                ? t : DateTime.Now,
            Temperature = c.Temperature,
            ApparentTemperature = c.ApparentTemperature,
            Humidity = c.Humidity,
            WeatherCode = c.WeatherCode,
            Description = text,
            Icon = icon,
            WindSpeed = c.WindSpeed,
            WindGusts = c.WindGusts,
            WindDirection = c.WindDirection,
            WindDirectionText = DisplayHelpers.CompassDirection(c.WindDirection)
        };
    }

    // ----- Classes that match Open-Meteo's JSON format -----

    private sealed class OpenMeteoResponse
    {
        [JsonPropertyName("current")] public OpenMeteoCurrent? Current { get; set; }
    }

    private sealed class OpenMeteoCurrent
    {
        [JsonPropertyName("time")] public string? Time { get; set; }
        [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
        [JsonPropertyName("apparent_temperature")] public double ApparentTemperature { get; set; }
        [JsonPropertyName("relative_humidity_2m")] public double Humidity { get; set; }
        [JsonPropertyName("weather_code")] public int WeatherCode { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double WindSpeed { get; set; }
        [JsonPropertyName("wind_direction_10m")] public double WindDirection { get; set; }
        [JsonPropertyName("wind_gusts_10m")] public double WindGusts { get; set; }
    }
}

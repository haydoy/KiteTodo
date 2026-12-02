namespace KiteTodo.Models;

/// <summary>Weather data in the shape the UI needs (independent of the API format).</summary>
public class WeatherInfo
{
    public string LocationName { get; set; } = "";
    public DateTime ObservedAt { get; set; }

    public double Temperature { get; set; }          // °C
    public double ApparentTemperature { get; set; }  // °C ("feels like")
    public double Humidity { get; set; }             // %

    public int WeatherCode { get; set; }
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";

    public double WindSpeed { get; set; }            // m/s
    public double WindGusts { get; set; }            // m/s
    public double WindDirection { get; set; }        // degrees
    public string WindDirectionText { get; set; } = "";
}

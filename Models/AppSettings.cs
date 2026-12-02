namespace KiteTodo.Models;

/// <summary>
/// Strongly-typed settings. Values come from the "AppSettings" section in appsettings.json.
/// To add a new setting: add a property here AND in appsettings.json.
/// </summary>
public class AppSettings
{
    public string LocationName { get; set; } = "My spot";
    public double Latitude { get; set; } = 55.6596;
    public double Longitude { get; set; } = 12.6496;

    /// <summary>Wind speed (m/s) that must be exceeded for kitesurfing to be "on".</summary>
    public double KiteMinWindMs { get; set; } = 5.0;

    /// <summary>Above this wind speed (m/s) we warn that it may be too strong.</summary>
    public double KiteMaxWindMs { get; set; } = 15.0;

    public int WeatherRefreshMinutes { get; set; } = 10;
    public int TopTodoCount { get; set; } = 3;

    /// <summary>Where to-dos are saved. Relative paths are relative to the project folder.</summary>
    public string DataFile { get; set; } = "Data/todos.json";
}

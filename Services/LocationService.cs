using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using KiteTodo.Models;
using Microsoft.Extensions.Options;

namespace KiteTodo.Services;

/// <summary>A place with a name and coordinates.</summary>
public record KiteSpot(string Name, double Latitude, double Longitude);

/// <summary>
/// Remembers which location the weather is shown for.
/// - Saved in Data/location.json (survives restarts)
/// - Uses the location in appsettings.json until you pick one in the app
/// </summary>
public class LocationService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _filePath;
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<LocationService> _logger;
    private readonly object _lock = new();
    private KiteSpot _current;

    /// <summary>Raised when the location changes, so pages can reload the weather.</summary>
    public event Action? OnChange;

    public LocationService(IWebHostEnvironment env, IOptions<AppSettings> options,
                           IHttpClientFactory httpFactory, ILogger<LocationService> logger)
    {
        _httpFactory = httpFactory;
        _logger = logger;

        var s = options.Value;

        // Save location.json in the same folder as todos.json
        var dataFile = Path.IsPathRooted(s.DataFile) ? s.DataFile : Path.Combine(env.ContentRootPath, s.DataFile);
        _filePath = Path.Combine(Path.GetDirectoryName(dataFile)!, "location.json");

        _current = new KiteSpot(s.LocationName, s.Latitude, s.Longitude); // default
        Load();
    }

    public KiteSpot Current
    {
        get { lock (_lock) return _current; }
    }

    public void Set(KiteSpot spot)
    {
        lock (_lock)
        {
            _current = spot;
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(spot, JsonOptions));
        }
        _logger.LogInformation("Location changed to {Name} ({Lat}, {Lon})", spot.Name, spot.Latitude, spot.Longitude);
        OnChange?.Invoke();
    }

    /// <summary>Search for places by name (Open-Meteo geocoding, free, no key).</summary>
    public async Task<List<KiteSpot>> SearchAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query)) return new();

        var url = "https://geocoding-api.open-meteo.com/v1/search" +
                  $"?name={Uri.EscapeDataString(query.Trim())}&count=8&language=en&format=json";

        var http = _httpFactory.CreateClient();
        var response = await http.GetFromJsonAsync<GeoResponse>(url, ct);

        return response?.Results?
            .Select(r => new KiteSpot(r.DisplayName, r.Latitude, r.Longitude))
            .ToList() ?? new();
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return;

            var saved = JsonSerializer.Deserialize<KiteSpot>(json, JsonOptions);
            if (saved is not null) _current = saved;
            _logger.LogInformation("Loaded saved location {Name}", _current.Name);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read {File}. Using default location.", _filePath);
        }
    }

    // ----- Classes that match Open-Meteo's geocoding JSON -----
    private sealed class GeoResponse
    {
        [JsonPropertyName("results")] public List<GeoResult>? Results { get; set; }
    }

    private sealed class GeoResult
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
        [JsonPropertyName("country")] public string? Country { get; set; }
        [JsonPropertyName("admin1")] public string? Region { get; set; }

        public string DisplayName => string.Join(", ",
            new[] { Name, Region, Country }.Where(x => !string.IsNullOrWhiteSpace(x)));
    }
}

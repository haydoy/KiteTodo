namespace KiteTodo.Models;

/// <summary>Small helpers for turning data into user-friendly text and icons.</summary>
public static class DisplayHelpers
{
    public static string PriorityIcon(Priority p) => p switch
    {
        Priority.Critical => "🔴",
        Priority.High => "🟠",
        Priority.Medium => "🔵",
        _ => "⚪"
    };

    public static string DeadlineText(DateTime? deadline)
    {
        if (deadline is null) return "No deadline";

        var d = deadline.Value;
        var diff = d - DateTime.Now;

        if (diff.TotalMinutes < 0) return $"⏰ Overdue ({d:dd MMM HH:mm})";
        if (diff.TotalHours < 24)
        {
            var hours = (int)Math.Ceiling(diff.TotalHours);
            return $"Due in {hours} hour{(hours == 1 ? "" : "s")} ({d:HH:mm})";
        }
        if (diff.TotalDays < 7)
        {
            var days = (int)Math.Ceiling(diff.TotalDays);
            return $"Due in {days} day{(days == 1 ? "" : "s")} ({d:ddd HH:mm})";
        }
        return $"Due {d:dd MMM yyyy}";
    }

    /// <summary>WMO weather codes used by Open-Meteo -> text + emoji.</summary>
    public static (string Text, string Icon) DescribeWeatherCode(int code) => code switch
    {
        0 => ("Clear sky", "☀️"),
        1 => ("Mainly clear", "🌤️"),
        2 => ("Partly cloudy", "⛅"),
        3 => ("Overcast", "☁️"),
        45 or 48 => ("Fog", "🌫️"),
        51 or 53 or 55 => ("Drizzle", "🌦️"),
        56 or 57 => ("Freezing drizzle", "🌧️"),
        61 or 63 or 65 => ("Rain", "🌧️"),
        66 or 67 => ("Freezing rain", "🌧️"),
        71 or 73 or 75 => ("Snow", "❄️"),
        77 => ("Snow grains", "🌨️"),
        80 or 81 or 82 => ("Rain showers", "🌦️"),
        85 or 86 => ("Snow showers", "🌨️"),
        95 => ("Thunderstorm", "⛈️"),
        96 or 99 => ("Thunderstorm with hail", "⛈️"),
        _ => ("Unknown", "❔")
    };

    public static string CompassDirection(double degrees)
    {
        string[] dirs = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE",
                          "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };
        var index = (int)Math.Round(((degrees % 360) + 360) % 360 / 22.5) % 16;
        return dirs[index];
    }
}

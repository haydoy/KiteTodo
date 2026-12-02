using KiteTodo.Models;
using Microsoft.Extensions.Options;

namespace KiteTodo.Services;

public enum KiteLevel { NoWind, Good, TooStrong }

public record KiteAdvice(KiteLevel Level, string Icon, string Title, string Message);

/// <summary>
/// 🪁 All kitesurf decision rules live here.
/// Want to add wind direction, gusts or temperature rules? Change Evaluate().
/// </summary>
public class KiteAdvisor
{
    private readonly AppSettings _settings;

    public KiteAdvisor(IOptions<AppSettings> options) => _settings = options.Value;

    public KiteAdvice Evaluate(WeatherInfo w)
    {
        var wind = $"{w.WindSpeed:0.0} m/s from {w.WindDirectionText} (gusts {w.WindGusts:0.0} m/s)";

        if (w.WindSpeed > _settings.KiteMaxWindMs)
            return new KiteAdvice(KiteLevel.TooStrong, "⚠️", "Very strong wind!",
                $"Wind is {wind}, above {_settings.KiteMaxWindMs:0.#} m/s. Experienced riders only, take care.");

        if (w.WindSpeed > _settings.KiteMinWindMs)
            return new KiteAdvice(KiteLevel.Good, "🪁", "Kitesurf time! Wind is up.",
                $"Wind is {wind}, above your {_settings.KiteMinWindMs:0.#} m/s threshold. Go ride!");

        return new KiteAdvice(KiteLevel.NoWind, "😴", "Not kite weather right now",
            $"Wind is {wind}. Needs more than {_settings.KiteMinWindMs:0.#} m/s.");
    }
}

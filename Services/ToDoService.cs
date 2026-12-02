using System.Text.Json;
using System.Text.Json.Serialization;
using KiteTodo.Models;
using Microsoft.Extensions.Options;

namespace KiteTodo.Services;

/// <summary>
/// Owns the to-do list: loading, saving (JSON file), sorting and changes.
/// All changes go through this class so they are always saved.
/// </summary>
public class TodoService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() } // saves "High" instead of 3
    };

    private readonly string _filePath;
    private readonly ILogger<TodoService> _logger;
    private readonly object _lock = new();
    private List<TodoItem> _items = new();

    /// <summary>Raised after any change, so open pages can refresh.</summary>
    public event Action? OnChange;

    public TodoService(IWebHostEnvironment env, IOptions<AppSettings> options, ILogger<TodoService> logger)
    {
        _logger = logger;
        var configured = options.Value.DataFile;
        _filePath = Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(env.ContentRootPath, configured);

        Load();
    }

    // ---------- Sorting (change this to change what "most important" means) ----------

    public static IEnumerable<TodoItem> SortByImportance(IEnumerable<TodoItem> items) => items
        .OrderBy(t => t.IsCompleted)                         // unfinished first
        .ThenByDescending(t => t.Priority)                   // highest priority first
        .ThenBy(t => t.Deadline ?? DateTime.MaxValue)        // earliest deadline first (none = last)
        .ThenBy(t => t.CreatedAt);                           // oldest first

    // ---------- Reading (returns copies, so the UI can't change data without saving) ----------

    public IReadOnlyList<TodoItem> GetAll()
    {
        lock (_lock) return SortByImportance(_items).Select(t => t with { }).ToList();
    }

    public IReadOnlyList<TodoItem> GetTopImportant(int count)
    {
        lock (_lock)
            return SortByImportance(_items.Where(t => !t.IsCompleted))
                .Take(count)
                .Select(t => t with { })
                .ToList();
    }

    public TodoItem? GetById(Guid id)
    {
        lock (_lock) return _items.FirstOrDefault(t => t.Id == id) is { } t ? t with { } : null;
    }

    // ---------- Changes (each one saves to disk) ----------

    public void Add(TodoItem item) => Mutate(items => items.Add(item with { }));

    public void Update(TodoItem item) => Mutate(items =>
    {
        var index = items.FindIndex(t => t.Id == item.Id);
        if (index >= 0) items[index] = item with { };
    });

    public void Delete(Guid id) => Mutate(items => items.RemoveAll(t => t.Id == id));

    public void ToggleComplete(Guid id) => Mutate(items =>
    {
        var t = items.Find(x => x.Id == id);
        if (t is null) return;
        t.IsCompleted = !t.IsCompleted;
        t.CompletedAt = t.IsCompleted ? DateTime.Now : null;
    });

    public void ClearCompleted() => Mutate(items => items.RemoveAll(t => t.IsCompleted));

    // ---------- Persistence ----------

    private void Mutate(Action<List<TodoItem>> change)
    {
        lock (_lock)
        {
            change(_items);
            Save();
        }
        OnChange?.Invoke();
    }

    private void Load()
    {
        if (!File.Exists(_filePath))
        {
            _logger.LogInformation("No saved to-dos yet. A new file will be created at {File}", _filePath);
            return;
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            _items = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions) ?? new();
            _logger.LogInformation("Loaded {Count} to-dos from {File}", _items.Count, _filePath);
        }
        catch (Exception ex)
        {
            // Never silently lose data: keep a copy of the broken file
            var backup = $"{_filePath}.corrupt-{DateTime.Now:yyyyMMddHHmmss}";
            File.Copy(_filePath, backup, overwrite: true);
            _logger.LogError(ex, "Could not read {File}. Backup saved to {Backup}", _filePath, backup);
            _items = new();
        }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        // Write to a temp file first, then swap -> the file is never half-written
        var tempFile = _filePath + ".tmp";
        File.WriteAllText(tempFile, JsonSerializer.Serialize(_items, JsonOptions));
        File.Move(tempFile, _filePath, overwrite: true);
    }
}

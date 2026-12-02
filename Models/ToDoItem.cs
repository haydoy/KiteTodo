using System.Text.Json.Serialization;

namespace KiteTodo.Models;

/// <summary>Higher number = more important. Add new levels here if needed.</summary>
public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

/// <summary>
/// One to-do. This is exactly what gets saved to todos.json.
/// Adding a new property here automatically saves it too.
/// </summary>
public record TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime? Deadline { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }

    [JsonIgnore] // calculated, not saved
    public bool IsOverdue => !IsCompleted && Deadline is { } d && d < DateTime.Now;
}

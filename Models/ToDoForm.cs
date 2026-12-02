using System.ComponentModel.DataAnnotations;

namespace KiteTodo.Models;

/// <summary>Model behind the add/edit form (with validation rules).</summary>
public class TodoForm
{
    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(200, ErrorMessage = "Title is too long (max 200 characters).")]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    public Priority Priority { get; set; } = Priority.Medium;

    public DateTime? Deadline { get; set; }

    public static TodoForm FromItem(TodoItem item) => new()
    {
        Title = item.Title,
        Description = item.Description,
        Priority = item.Priority,
        Deadline = item.Deadline
    };

    /// <summary>Copies the form values onto a to-do (new or existing).</summary>
    public TodoItem ApplyTo(TodoItem item)
    {
        item.Title = Title.Trim();
        item.Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
        item.Priority = Priority;
        item.Deadline = Deadline;
        return item;
    }
}

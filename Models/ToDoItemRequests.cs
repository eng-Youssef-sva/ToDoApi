using System.ComponentModel.DataAnnotations;

namespace ToDoApi.Models;

public sealed class CreateToDoItemRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Notes { get; init; }
}

public sealed class UpdateToDoItemRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Notes { get; init; }

    public bool IsCompleted { get; init; }
}

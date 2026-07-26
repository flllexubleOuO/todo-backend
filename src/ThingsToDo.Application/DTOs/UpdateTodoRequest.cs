using System.ComponentModel.DataAnnotations;

namespace ThingsToDo.Application.DTOs;

public sealed record UpdateTodoRequest(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    [StringLength(2000)] string? Description,
    bool IsCompleted);

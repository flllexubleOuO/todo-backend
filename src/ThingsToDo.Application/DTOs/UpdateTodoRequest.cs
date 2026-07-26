using System.ComponentModel.DataAnnotations;

namespace ThingsToDo.Application.DTOs;

public sealed record UpdateTodoRequest(
    [property: Required, StringLength(200, MinimumLength = 1)] string Title,
    [property: StringLength(2000)] string? Description,
    bool IsCompleted);

using ThingsToDo.Application.DTOs;
using ThingsToDo.Application.Interfaces;
using ThingsToDo.Domain.Entities;

namespace ThingsToDo.Application.Services;

public sealed class TodoService(ITodoRepository repository)
{
    public async Task<IReadOnlyList<TodoResponse>> GetAllAsync(
        bool? isCompleted,
        CancellationToken cancellationToken)
    {
        var todos = await repository.GetAllAsync(isCompleted, cancellationToken);
        return todos.Select(Map).ToArray();
    }

    public async Task<TodoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        return todo is null ? null : Map(todo);
    }

    public async Task<TodoResponse> CreateAsync(
        CreateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = TodoItem.Create(request.Title, request.Description);
        await repository.AddAsync(todo, cancellationToken);
        return Map(todo);
    }

    public async Task<TodoResponse?> UpdateAsync(
        Guid id,
        UpdateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return null;
        }

        todo.Update(request.Title, request.Description, request.IsCompleted);
        await repository.UpdateAsync(todo, cancellationToken);
        return Map(todo);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return false;
        }

        await repository.DeleteAsync(todo, cancellationToken);
        return true;
    }

    private static TodoResponse Map(TodoItem todo) =>
        new(
            todo.Id,
            todo.Title,
            todo.Description,
            todo.IsCompleted,
            todo.CreatedAtUtc,
            todo.UpdatedAtUtc);
}

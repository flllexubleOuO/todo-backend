using ThingsToDo.Domain.Entities;

namespace ThingsToDo.Application.Interfaces;

public interface ITodoRepository
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(bool? isCompleted, CancellationToken cancellationToken);
    Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(TodoItem todo, CancellationToken cancellationToken);
    Task UpdateAsync(TodoItem todo, CancellationToken cancellationToken);
    Task DeleteAsync(TodoItem todo, CancellationToken cancellationToken);
}

using Microsoft.EntityFrameworkCore;
using ThingsToDo.Application.Interfaces;
using ThingsToDo.Domain.Entities;
using ThingsToDo.Infrastructure.Persistence;

namespace ThingsToDo.Infrastructure.Repositories;

public sealed class TodoRepository(AppDbContext dbContext) : ITodoRepository
{
    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(
        bool? isCompleted,
        CancellationToken cancellationToken)
    {
        IQueryable<TodoItem> query = dbContext.Todos.AsNoTracking();

        if (isCompleted.HasValue)
        {
            query = query.Where(todo => todo.IsCompleted == isCompleted.Value);
        }

        return await query
            .OrderByDescending(todo => todo.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Todos.FirstOrDefaultAsync(todo => todo.Id == id, cancellationToken);

    public async Task AddAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        await dbContext.Todos.AddAsync(todo, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        dbContext.Todos.Update(todo);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TodoItem todo, CancellationToken cancellationToken)
    {
        dbContext.Todos.Remove(todo);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

using ThingsToDo.Application.DTOs;
using ThingsToDo.Application.Interfaces;
using ThingsToDo.Application.Services;
using ThingsToDo.Domain.Entities;
using Xunit;

namespace ThingsToDo.UnitTests;

public sealed class TodoServiceTests
{
    [Fact]
    public async Task CreateAsync_TrimsInputAndPersistsTodo()
    {
        var repository = new FakeTodoRepository();
        var service = new TodoService(repository);

        var result = await service.CreateAsync(
            new CreateTodoRequest("  Learn Terraform  ", "  Build AWS infrastructure  "),
            CancellationToken.None);

        Assert.Equal("Learn Terraform", result.Title);
        Assert.Equal("Build AWS infrastructure", result.Description);
        Assert.False(result.IsCompleted);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenTodoDoesNotExist()
    {
        var service = new TodoService(new FakeTodoRepository());

        var result = await service.UpdateAsync(
            Guid.NewGuid(),
            new UpdateTodoRequest("Missing", null, true),
            CancellationToken.None);

        Assert.Null(result);
    }

    private sealed class FakeTodoRepository : ITodoRepository
    {
        public List<TodoItem> Items { get; } = new();

        public Task<IReadOnlyList<TodoItem>> GetAllAsync(
            bool? isCompleted,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<TodoItem> result = Items
                .Where(item => !isCompleted.HasValue || item.IsCompleted == isCompleted.Value)
                .ToArray();
            return Task.FromResult(result);
        }

        public Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(item => item.Id == id));

        public Task AddAsync(TodoItem todo, CancellationToken cancellationToken)
        {
            Items.Add(todo);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(TodoItem todo, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task DeleteAsync(TodoItem todo, CancellationToken cancellationToken)
        {
            Items.Remove(todo);
            return Task.CompletedTask;
        }
    }
}

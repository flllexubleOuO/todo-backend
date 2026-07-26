using Microsoft.EntityFrameworkCore;
using ThingsToDo.Domain.Entities;

namespace ThingsToDo.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> Todos => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var todo = modelBuilder.Entity<TodoItem>();

        todo.ToTable("todos");
        todo.HasKey(item => item.Id);

        todo.Property(item => item.Id).HasColumnName("id");
        todo.Property(item => item.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();
        todo.Property(item => item.Description)
            .HasColumnName("description")
            .HasMaxLength(2000);
        todo.Property(item => item.IsCompleted)
            .HasColumnName("is_completed")
            .IsRequired();
        todo.Property(item => item.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();
        todo.Property(item => item.UpdatedAtUtc)
            .HasColumnName("updated_at_utc")
            .IsRequired();

        todo.HasIndex(item => item.IsCompleted)
            .HasDatabaseName("ix_todos_is_completed");
    }
}

namespace ThingsToDo.Domain.Entities;

public sealed class TodoItem
{
    private TodoItem()
    {
    }

    private TodoItem(string title, string? description)
    {
        Id = Guid.NewGuid();
        Title = NormalizeTitle(title);
        Description = NormalizeDescription(description);
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static TodoItem Create(string title, string? description = null) =>
        new(title, description);

    public void Update(string title, string? description, bool isCompleted)
    {
        Title = NormalizeTitle(title);
        Description = NormalizeDescription(description);
        IsCompleted = isCompleted;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var normalized = title.Trim();
        if (normalized.Length > 200)
        {
            throw new ArgumentException("Title cannot exceed 200 characters.", nameof(title));
        }

        return normalized;
    }

    private static string? NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var normalized = description.Trim();
        if (normalized.Length > 2000)
        {
            throw new ArgumentException("Description cannot exceed 2000 characters.", nameof(description));
        }

        return normalized;
    }
}

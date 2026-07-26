using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ThingsToDo.Application.Interfaces;
using ThingsToDo.Infrastructure.Persistence;
using ThingsToDo.Infrastructure.Repositories;

namespace ThingsToDo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A PostgreSQL connection string is required.", nameof(connectionString));
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<ITodoRepository, TodoRepository>();
        return services;
    }
}

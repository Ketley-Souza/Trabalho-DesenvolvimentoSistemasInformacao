using Arena.Domain.Repositories;
using Arena.Infrastructure.Data;
using Arena.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Arena.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registra o DbContext (PostgreSQL) e os repositórios, para que a camada Web
    /// não precise conhecer as classes concretas.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<ArenaDbContext>(opcoes => opcoes.UseNpgsql(connectionString));

        services.AddScoped<IQuadraRepository, QuadraRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();

        return services;
    }
}

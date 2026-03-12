using DesarrolloColombia.Application.Abstractions.Persistence;
using DesarrolloColombia.Infrastructure.Persistence;
using DesarrolloColombia.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DesarrolloColombia.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = BuildSqliteConnectionString(configuration.GetConnectionString("DefaultConnection"));

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    private static string BuildSqliteConnectionString(string? configuredConnection)
    {
        var baseConnection = string.IsNullOrWhiteSpace(configuredConnection)
            ? "Data Source=data/desarrollo_colombia.db;Foreign Keys=True;Default Timeout=30"
            : configuredConnection;

        var builder = new SqliteConnectionStringBuilder(baseConnection);

        if (!Path.IsPathRooted(builder.DataSource))
        {
            var absolutePath = Path.GetFullPath(builder.DataSource, Directory.GetCurrentDirectory());
            var directory = Path.GetDirectoryName(absolutePath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            builder.DataSource = absolutePath;
        }

        builder.ForeignKeys = true;
        return builder.ToString();
    }
}

using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DesarrolloColombia.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProyectoService, ProyectoService>();
        services.AddScoped<ITareaService, TareaService>();
        services.AddScoped<IResponsableService, ResponsableService>();
        services.AddScoped<IAsignacionService, AsignacionService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}

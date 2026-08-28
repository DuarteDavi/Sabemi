namespace WebhookPagamentos.Infrastructure;

using Application.Interfaces;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories;
using Services;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, bool useSqlite = false)
    {
        services.AddDbContext<WebhookPagamentosContext>(options =>
        {
            if (useSqlite)
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                options.UseSqlServer(connectionString);
            }
        });

        services.AddScoped<IEventoLogRepository, EventoLogRepository>();
        services.AddSingleton<ProcessadorWebhookBackgroundService>();
        services.AddSingleton<IProcessadorWebhook>(sp => sp.GetRequiredService<ProcessadorWebhookBackgroundService>());
        services.AddHostedService<ProcessadorWebhookBackgroundService>(sp => sp.GetRequiredService<ProcessadorWebhookBackgroundService>());

        return services;
    }
}

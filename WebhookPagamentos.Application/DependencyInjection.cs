namespace WebhookPagamentos.Application;

using Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Services;
using Validators;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPagamentoService, PagamentoService>();
        services.AddScoped<WebhookPagamentoValidator>();

        return services;
    }
}

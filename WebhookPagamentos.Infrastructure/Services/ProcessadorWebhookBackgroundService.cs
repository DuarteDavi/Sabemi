namespace WebhookPagamentos.Infrastructure.Services;

using Application.Interfaces;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Linq;

public class ProcessadorWebhookBackgroundService : BackgroundService, IProcessadorWebhook
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ProcessadorWebhookBackgroundService> _logger;
    private readonly ConcurrentQueue<int> _filaProcessamento = new();
    private readonly CancellationTokenSource _cts = new();

    public ProcessadorWebhookBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<ProcessadorWebhookBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public void AdicionarAFila(int idEvento)
    {
        _filaProcessamento.Enqueue(idEvento);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ProcessadorWebhookBackgroundService iniciado");

        // Retrieve pending events from database on startup
        using (var scope = _serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<WebhookPagamentosContext>();
            var pendingEvents = await context.EventosLog
                .Where(e => !e.Processado)
                .Select(e => e.Id)
                .ToListAsync(stoppingToken);

            foreach (var eventId in pendingEvents)
            {
                _filaProcessamento.Enqueue(eventId);
                _logger.LogInformation("Evento pendente {EventId} adicionado à fila de processamento", eventId);
            }
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_filaProcessamento.TryDequeue(out var idEvento))
                {
                    await ProcessarEventoAsync(idEvento, stoppingToken);
                }
                else
                {
                    await Task.Delay(100, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no processador de background");
                await Task.Delay(1000, stoppingToken);
            }
        }

        _logger.LogInformation("ProcessadorWebhookBackgroundService parado");
    }

    private async Task ProcessarEventoAsync(int idEvento, CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<WebhookPagamentosContext>();

        try
        {
            var evento = await context.EventosLog.FirstOrDefaultAsync(e => e.Id == idEvento, cancellationToken);

            if (evento == null)
            {
                _logger.LogWarning("Evento {IdEvento} não encontrado para processamento", idEvento);
                return;
            }

            await Task.Delay(2000, cancellationToken);

            evento.Processado = true;
            context.EventosLog.Update(evento);
            await context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Evento {IdTransacao} processado com sucesso", evento.IdTransacao);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar evento {IdEvento}", idEvento);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Parando ProcessadorWebhookBackgroundService...");
        await base.StopAsync(cancellationToken);
    }
}

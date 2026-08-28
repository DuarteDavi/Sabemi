namespace WebhookPagamentos.Application.Services;

using DTOs;
using Domain.Entities;
using Interfaces;
using Microsoft.Extensions.Logging;

public class PagamentoService : IPagamentoService
{
    private readonly IEventoLogRepository _repository;
    private readonly ILogger<PagamentoService> _logger;
    private readonly IProcessadorWebhook? _processador;

    public PagamentoService(
        IEventoLogRepository repository,
        ILogger<PagamentoService> logger,
        IProcessadorWebhook? processador = null)
    {
        _repository = repository;
        _logger = logger;
        _processador = processador;
    }

    public async Task<WebhookPagamentoResponse> ProcessarWebhookAsync(WebhookPagamentoRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var eventoExistente = await _repository.GetByIdTransacaoAsync(request.IdTransacao, cancellationToken);

            if (eventoExistente != null)
            {
                _logger.LogInformation("Webhook duplicado recebido: {IdTransacao}", request.IdTransacao);
                return new WebhookPagamentoResponse
                {
                    Sucesso = true,
                    Mensagem = "Webhook já processado (idempotência)",
                    IdTransacao = request.IdTransacao
                };
            }

            var evento = new EventoLog
            {
                IdTransacao = request.IdTransacao,
                IdContrato = request.IdContrato,
                Valor = request.Valor,
                DataPagamento = request.DataPagamento,
                Status = request.Status,
                DataRecebimento = DateTime.UtcNow,
                Processado = false
            };

            await _repository.AddAsync(evento, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            _processador?.AdicionarAFila(evento.Id);

            _logger.LogInformation("Webhook recebido e enfileirado: {IdTransacao}", request.IdTransacao);

            return new WebhookPagamentoResponse
            {
                Sucesso = true,
                Mensagem = "Webhook recebido com sucesso",
                IdTransacao = request.IdTransacao
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar webhook: {IdTransacao}", request.IdTransacao);
            throw;
        }
    }

    public async Task<IEnumerable<EventoLogResponse>> ListarEventosAsync(CancellationToken cancellationToken = default)
    {
        var eventos = await _repository.GetAllAsync(cancellationToken);
        return eventos.Select(MapearParaResponse);
    }

    public async Task<IEnumerable<EventoLogResponse>> FiltrarPorStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        var eventos = await _repository.GetByStatusAsync(status, cancellationToken);
        return eventos.Select(MapearParaResponse);
    }

    public async Task<IEnumerable<EventoLogResponse>> FiltrarPorContratoAsync(string idContrato, CancellationToken cancellationToken = default)
    {
        var eventos = await _repository.GetByIdContratoAsync(idContrato, cancellationToken);
        return eventos.Select(MapearParaResponse);
    }

    private static EventoLogResponse MapearParaResponse(EventoLog evento)
    {
        return new EventoLogResponse
        {
            Id = evento.Id,
            IdTransacao = evento.IdTransacao,
            IdContrato = evento.IdContrato,
            Valor = evento.Valor,
            DataPagamento = evento.DataPagamento,
            Status = evento.Status,
            DataRecebimento = evento.DataRecebimento,
            Processado = evento.Processado,
            ErroProcessamento = evento.ErroProcessamento
        };
    }
}

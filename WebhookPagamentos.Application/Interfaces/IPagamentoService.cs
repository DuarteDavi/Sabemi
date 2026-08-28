namespace WebhookPagamentos.Application.Interfaces;

using DTOs;

public interface IPagamentoService
{
    Task<WebhookPagamentoResponse> ProcessarWebhookAsync(WebhookPagamentoRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventoLogResponse>> ListarEventosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<EventoLogResponse>> FiltrarPorStatusAsync(string status, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventoLogResponse>> FiltrarPorContratoAsync(string idContrato, CancellationToken cancellationToken = default);
}

namespace WebhookPagamentos.Application.Interfaces;

using Domain.Entities;

public interface IEventoLogRepository
{
    Task<EventoLog?> GetByIdTransacaoAsync(string idTransacao, CancellationToken cancellationToken = default);
    Task<EventoLog> AddAsync(EventoLog evento, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventoLog>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<EventoLog>> GetByIdContratoAsync(string idContrato, CancellationToken cancellationToken = default);
    Task<IEnumerable<EventoLog>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

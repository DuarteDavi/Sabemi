namespace WebhookPagamentos.Infrastructure.Repositories;

using Application.Interfaces;
using Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class EventoLogRepository : IEventoLogRepository
{
    private readonly WebhookPagamentosContext _context;

    public EventoLogRepository(WebhookPagamentosContext context)
    {
        _context = context;
    }

    public async Task<EventoLog?> GetByIdTransacaoAsync(string idTransacao, CancellationToken cancellationToken = default)
    {
        return await _context.EventosLog.FirstOrDefaultAsync(e => e.IdTransacao == idTransacao, cancellationToken);
    }

    public async Task<EventoLog> AddAsync(EventoLog evento, CancellationToken cancellationToken = default)
    {
        await _context.EventosLog.AddAsync(evento, cancellationToken);
        return evento;
    }

    public async Task<IEnumerable<EventoLog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.EventosLog.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventoLog>> GetByIdContratoAsync(string idContrato, CancellationToken cancellationToken = default)
    {
        return await _context.EventosLog
            .Where(e => e.IdContrato == idContrato)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EventoLog>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        return await _context.EventosLog
            .Where(e => e.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}

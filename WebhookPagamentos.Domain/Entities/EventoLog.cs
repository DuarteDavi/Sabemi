namespace WebhookPagamentos.Domain.Entities;

public class EventoLog
{
    public int Id { get; set; }
    public string IdTransacao { get; set; } = null!;
    public string IdContrato { get; set; } = null!;
    public decimal Valor { get; set; }
    public DateTime DataPagamento { get; set; }
    public string Status { get; set; } = null!;
    public DateTime DataRecebimento { get; set; } = DateTime.UtcNow;
    public bool Processado { get; set; }
    public string? ErroProcessamento { get; set; }
}

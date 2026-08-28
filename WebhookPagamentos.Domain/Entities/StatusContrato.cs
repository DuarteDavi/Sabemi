namespace WebhookPagamentos.Domain.Entities;

public class StatusContrato
{
    public int Id { get; set; }
    public string IdContrato { get; set; } = null!;
    public decimal SaldoRestante { get; set; }
    public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Ativo";
}

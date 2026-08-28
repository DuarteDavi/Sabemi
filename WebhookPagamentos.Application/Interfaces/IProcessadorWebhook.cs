namespace WebhookPagamentos.Application.Interfaces;

public interface IProcessadorWebhook
{
    void AdicionarAFila(int idEvento);
}

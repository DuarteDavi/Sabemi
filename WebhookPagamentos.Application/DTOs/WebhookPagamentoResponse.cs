namespace WebhookPagamentos.Application.DTOs;

using System.Text.Json.Serialization;

public class WebhookPagamentoResponse
{
    [JsonPropertyName("sucesso")]
    public bool Sucesso { get; set; }

    [JsonPropertyName("mensagem")]
    public string Mensagem { get; set; } = null!;

    [JsonPropertyName("id_transacao")]
    public string? IdTransacao { get; set; }
}

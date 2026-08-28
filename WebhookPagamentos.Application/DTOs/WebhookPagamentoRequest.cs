namespace WebhookPagamentos.Application.DTOs;

using System.Text.Json.Serialization;

public class WebhookPagamentoRequest
{
    [JsonPropertyName("id_transacao")]
    public string IdTransacao { get; set; } = null!;

    [JsonPropertyName("id_contrato")]
    public string IdContrato { get; set; } = null!;

    [JsonPropertyName("valor")]
    public decimal Valor { get; set; }

    [JsonPropertyName("data_pagamento")]
    public DateTime DataPagamento { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;
}

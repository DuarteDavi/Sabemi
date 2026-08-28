namespace WebhookPagamentos.Application.DTOs;

using System.Text.Json.Serialization;

public class EventoLogResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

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

    [JsonPropertyName("data_recebimento")]
    public DateTime DataRecebimento { get; set; }

    [JsonPropertyName("processado")]
    public bool Processado { get; set; }

    [JsonPropertyName("erro_processamento")]
    public string? ErroProcessamento { get; set; }
}

namespace WebhookPagamentos.Api.Controllers;

using Application.DTOs;
using Application.Interfaces;
using Application.Validators;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class WebhooksController : ControllerBase
{
    private readonly IPagamentoService _pagamentoService;
    private readonly WebhookPagamentoValidator _validator;
    private readonly ILogger<WebhooksController> _logger;

    public WebhooksController(
        IPagamentoService pagamentoService,
        WebhookPagamentoValidator validator,
        ILogger<WebhooksController> logger)
    {
        _pagamentoService = pagamentoService;
        _validator = validator;
        _logger = logger;
    }

    /// <summary>
    /// Recebe um webhook de pagamento e o processa de forma assíncrona.
    /// Requer autenticação via header X-API-Key.
    /// </summary>
    /// <remarks>
    /// Exemplo de payload:
    /// {
    ///   "id_transacao": "TRX-TESTE-001",
    ///   "id_contrato": "CTR-CLIENTE-001",
    ///   "valor": 299.90,
    ///   "data_pagamento": "2026-08-27T20:00:00Z",
    ///   "status": "Sucesso"
    /// }
    ///
    /// Respostas:
    /// - 202 Accepted: Webhook recebido com sucesso (processamento assíncrono)
    /// - 400 Bad Request: Dados inválidos
    /// - 401 Unauthorized: API Key inválida ou ausente
    /// - 500 Internal Server Error: Erro ao processar
    /// </remarks>
    [HttpPost("pagamento")]
    [Produces("application/json")]
    public async Task<ActionResult<WebhookPagamentoResponse>> ProcessarPagamento(
        [FromBody] WebhookPagamentoRequest request,
        [FromHeader(Name = "X-API-Key")] string? apiKey,
        CancellationToken cancellationToken)
    {
        if (!ValidarApiKey(apiKey))
        {
            _logger.LogWarning("Requisição não autorizada");
            return Unauthorized(new { mensagem = "ApiKey inválida" });
        }

        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Validação falhou: {@Erros}", validationResult.Errors);
            return BadRequest(new
            {
                sucesso = false,
                mensagem = "Dados inválidos",
                erros = validationResult.Errors.Select(e => e.ErrorMessage)
            });
        }

        try
        {
            var response = await _pagamentoService.ProcessarWebhookAsync(request, cancellationToken);
            _logger.LogInformation("Webhook processado: {IdTransacao}", request.IdTransacao);
            return Accepted(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar webhook");
            return StatusCode(500, new
            {
                sucesso = false,
                mensagem = "Erro ao processar webhook"
            });
        }
    }

    [HttpGet("eventos")]
    [Produces("application/json")]
    public async Task<ActionResult<IEnumerable<EventoLogResponse>>> ListarEventos(CancellationToken cancellationToken)
    {
        var eventos = await _pagamentoService.ListarEventosAsync(cancellationToken);
        return Ok(eventos);
    }

    [HttpGet("eventos/filtrar")]
    [Produces("application/json")]
    public async Task<ActionResult<IEnumerable<EventoLogResponse>>> FiltrarEventos(
        [FromQuery] string? status,
        [FromQuery] string? idContrato,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(status))
        {
            var eventosPorStatus = await _pagamentoService.FiltrarPorStatusAsync(status, cancellationToken);
            return Ok(eventosPorStatus);
        }

        if (!string.IsNullOrEmpty(idContrato))
        {
            var eventosPorContrato = await _pagamentoService.FiltrarPorContratoAsync(idContrato, cancellationToken);
            return Ok(eventosPorContrato);
        }

        return BadRequest(new { mensagem = "Forneça 'status' ou 'idContrato' como filtro" });
    }

    private bool ValidarApiKey(string? apiKey)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            return false;
        }

        var expectedApiKey = Environment.GetEnvironmentVariable("API_KEY");
        if (string.IsNullOrEmpty(expectedApiKey))
        {
            _logger.LogError("Variável de ambiente API_KEY não configurada");
            return false;
        }

        return apiKey == expectedApiKey;
    }
}

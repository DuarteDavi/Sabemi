namespace WebhookPagamentos.Tests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;
using System.Text.Json;
using WebhookPagamentos.Api;
using WebhookPagamentos.Infrastructure.Data;
using Xunit;

public class WebhookTestFixture : IAsyncLifetime
{
    public WebApplicationFactory<Program> Factory = null!;
    private WebhookPagamentosContext? _context;

    public async Task InitializeAsync()
    {
        Environment.SetEnvironmentVariable("API_KEY", "test-api-key-12345");

        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var dbContext = services.FirstOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<WebhookPagamentosContext>));

                    if (dbContext != null)
                    {
                        services.Remove(dbContext);
                    }

                    services.AddDbContext<WebhookPagamentosContext>(options =>
                        options.UseInMemoryDatabase("TestDb_SharedInstance"));
                });
            });

        using (var scope = Factory.Services.CreateScope())
        {
            _context = scope.ServiceProvider.GetRequiredService<WebhookPagamentosContext>();
        }

        await Task.CompletedTask;
    }

    public HttpClient CreateClient(bool withApiKey = true)
    {
        var client = Factory.CreateClient();
        if (withApiKey)
        {
            client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key-12345");
        }
        return client;
    }

    public async Task ClearDatabaseAsync()
    {
        using (var scope = Factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<WebhookPagamentosContext>();
            var eventos = await context.EventosLog.ToListAsync();
            foreach (var evento in eventos)
            {
                context.EventosLog.Remove(evento);
            }
            await context.SaveChangesAsync();
        }
    }

    public async Task DisposeAsync()
    {
        Factory?.Dispose();
        await Task.CompletedTask;
    }
}

[CollectionDefinition("WebhookIntegrationTestCollection")]
public class WebhookIntegrationTestCollection : ICollectionFixture<WebhookTestFixture>
{
}

[Collection("WebhookIntegrationTestCollection")]
public class WebhookIntegrationTests
{
    private readonly WebhookTestFixture _fixture;

    public WebhookIntegrationTests(WebhookTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task PostWebhook_ComPayloadValido_DeveRetornar202()
    {
        var client = _fixture.CreateClient();
        var payload = new
        {
            id_transacao = "TRX-001",
            id_contrato = "CTR-001",
            valor = 100.50m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/webhooks/pagamento", content);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

        Assert.True(result.GetProperty("sucesso").GetBoolean());
        Assert.Equal("Webhook recebido com sucesso", result.GetProperty("mensagem").GetString());
        Assert.Equal("TRX-001", result.GetProperty("id_transacao").GetString());
    }

    [Fact]
    public async Task PostWebhook_SemApiKey_DeveRetornar401()
    {
        var client = _fixture.CreateClient(withApiKey: false);

        var payload = new
        {
            id_transacao = "TRX-002",
            id_contrato = "CTR-002",
            valor = 200.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/webhooks/pagamento", content);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostWebhook_ComApiKeyInvalida_DeveRetornar401()
    {
        var client = _fixture.CreateClient(withApiKey: false);
        client.DefaultRequestHeaders.Add("X-API-Key", "invalid-key");

        var payload = new
        {
            id_transacao = "TRX-003",
            id_contrato = "CTR-003",
            valor = 300.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/webhooks/pagamento", content);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostWebhook_ComValorNegativo_DeveRetornar400()
    {
        var client = _fixture.CreateClient();
        var payload = new
        {
            id_transacao = "TRX-004",
            id_contrato = "CTR-004",
            valor = -50.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/webhooks/pagamento", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

        Assert.False(result.GetProperty("sucesso").GetBoolean());
        Assert.Equal("Dados inválidos", result.GetProperty("mensagem").GetString());
    }

    [Fact]
    public async Task PostWebhook_ComStatusInvalido_DeveRetornar400()
    {
        var client = _fixture.CreateClient();
        var payload = new
        {
            id_transacao = "TRX-005",
            id_contrato = "CTR-005",
            valor = 500.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Pendente"
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/webhooks/pagamento", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostWebhook_Duplicado_DeveRetornarIdempotencia()
    {
        var client = _fixture.CreateClient();
        var payload = new
        {
            id_transacao = "TRX-DUP-001",
            id_contrato = "CTR-DUP-001",
            valor = 100.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);
        var content1 = new StringContent(json, Encoding.UTF8, "application/json");

        var response1 = await client.PostAsync("/api/webhooks/pagamento", content1);
        Assert.Equal(HttpStatusCode.Accepted, response1.StatusCode);

        var content2 = new StringContent(json, Encoding.UTF8, "application/json");
        var response2 = await client.PostAsync("/api/webhooks/pagamento", content2);

        Assert.Equal(HttpStatusCode.Accepted, response2.StatusCode);

        var responseBody = await response2.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

        Assert.True(result.GetProperty("sucesso").GetBoolean());
        Assert.Contains("idempotência", result.GetProperty("mensagem").GetString());
    }

    [Fact]
    public async Task GetEventos_DeveRetornarListaVazia()
    {
        await _fixture.ClearDatabaseAsync();
        var client = _fixture.CreateClient();
        var response = await client.GetAsync("/api/webhooks/eventos");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement[]>(responseBody);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetEventos_AposPersistencia_DeveRetornarEventos()
    {
        await _fixture.ClearDatabaseAsync();
        var client = _fixture.CreateClient();
        var payload = new
        {
            id_transacao = "TRX-LIST-001",
            id_contrato = "CTR-LIST-001",
            valor = 100.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await client.PostAsync("/api/webhooks/pagamento", content);

        await Task.Delay(100);

        var response = await client.GetAsync("/api/webhooks/eventos");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement[]>(responseBody);

        Assert.NotEmpty(result);
        Assert.Equal("TRX-LIST-001", result[0].GetProperty("id_transacao").GetString());
    }

    [Fact]
    public async Task FiltrarPorStatus_DeveRetornarEventosFiltrados()
    {
        await _fixture.ClearDatabaseAsync();
        var client = _fixture.CreateClient();
        var payload1 = new
        {
            id_transacao = "TRX-FIL-001",
            id_contrato = "CTR-FIL-001",
            valor = 100.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json1 = JsonSerializer.Serialize(payload1);
        var content1 = new StringContent(json1, Encoding.UTF8, "application/json");
        await client.PostAsync("/api/webhooks/pagamento", content1);

        var payload2 = new
        {
            id_transacao = "TRX-FIL-002",
            id_contrato = "CTR-FIL-002",
            valor = 200.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Erro"
        };

        var json2 = JsonSerializer.Serialize(payload2);
        var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
        await client.PostAsync("/api/webhooks/pagamento", content2);

        await Task.Delay(100);

        var response = await client.GetAsync("/api/webhooks/eventos/filtrar?status=Sucesso");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement[]>(responseBody);

        Assert.Single(result);
        Assert.Equal("Sucesso", result[0].GetProperty("status").GetString());
    }

    [Fact]
    public async Task FiltrarPorContrato_DeveRetornarEventosFiltrados()
    {
        await _fixture.ClearDatabaseAsync();
        var client = _fixture.CreateClient();
        var payload1 = new
        {
            id_transacao = "TRX-CTR-001",
            id_contrato = "CTR-ESPECIFICA",
            valor = 100.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json1 = JsonSerializer.Serialize(payload1);
        var content1 = new StringContent(json1, Encoding.UTF8, "application/json");
        await client.PostAsync("/api/webhooks/pagamento", content1);

        var payload2 = new
        {
            id_transacao = "TRX-CTR-002",
            id_contrato = "CTR-OUTRA",
            valor = 200.00m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json2 = JsonSerializer.Serialize(payload2);
        var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
        await client.PostAsync("/api/webhooks/pagamento", content2);

        await Task.Delay(100);

        var response = await client.GetAsync("/api/webhooks/eventos/filtrar?idContrato=CTR-ESPECIFICA");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement[]>(responseBody);

        Assert.Single(result);
        Assert.Equal("CTR-ESPECIFICA", result[0].GetProperty("id_contrato").GetString());
    }

    [Fact]
    public async Task PostWebhook_Concurrent_DeveRetornarSucessoSemErroInterno()
    {
        await _fixture.ClearDatabaseAsync();
        var client = _fixture.CreateClient();

        var payload = new
        {
            id_transacao = "TRX-CONCURRENT-TEST",
            id_contrato = "CTR-CONCURRENT-TEST",
            valor = 999.99m,
            data_pagamento = DateTime.UtcNow.AddDays(-1).ToString("O"),
            status = "Sucesso"
        };

        var json = JsonSerializer.Serialize(payload);

        // Send two requests concurrently with same transaction ID
        var task1 = client.PostAsync("/api/webhooks/pagamento", new StringContent(json, Encoding.UTF8, "application/json"));
        var task2 = client.PostAsync("/api/webhooks/pagamento", new StringContent(json, Encoding.UTF8, "application/json"));

        await Task.WhenAll(task1, task2);

        var response1 = await task1;
        var response2 = await task2;

        // Both should succeed with 202 (neither should return 500)
        Assert.Equal(HttpStatusCode.Accepted, response1.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, response2.StatusCode);

        // Verify at least one transaction was recorded
        var getResponse = await client.GetAsync("/api/webhooks/eventos/filtrar?idContrato=CTR-CONCURRENT-TEST");
        var responseBody = await getResponse.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement[]>(responseBody);

        Assert.NotEmpty(result);
        Assert.True(result.Length >= 1, "At least one record should exist");
        Assert.Equal("TRX-CONCURRENT-TEST", result[0].GetProperty("id_transacao").GetString());
    }
}

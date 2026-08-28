namespace WebhookPagamentos.Tests;

using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Application.Validators;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using WebhookPagamentos.Infrastructure.Data;

public class PagamentoServiceTests
{
    private readonly Mock<IEventoLogRepository> _repositoryMock;
    private readonly Mock<ILogger<PagamentoService>> _loggerMock;
    private readonly PagamentoService _service;

    public PagamentoServiceTests()
    {
        _repositoryMock = new Mock<IEventoLogRepository>();
        _loggerMock = new Mock<ILogger<PagamentoService>>();
        _service = new PagamentoService(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ProcessarWebhook_ComDadosValidos_DeveRetornarSucesso()
    {
        var request = new WebhookPagamentoRequest
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        };

        _repositoryMock.Setup(x => x.GetByIdTransacaoAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((EventoLog?)null);
        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<EventoLog>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EventoLog { IdTransacao = request.IdTransacao });
        _repositoryMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var response = await _service.ProcessarWebhookAsync(request);

        Assert.NotNull(response);
        Assert.True(response.Sucesso);
        Assert.Equal("Webhook recebido com sucesso", response.Mensagem);
        Assert.Equal(request.IdTransacao, response.IdTransacao);
    }

    [Fact]
    public async Task ProcessarWebhook_ComDuplicidade_DeveRetornarIdempotencia()
    {
        var idTransacao = "TRX002";
        var request = new WebhookPagamentoRequest
        {
            IdTransacao = idTransacao,
            IdContrato = "CTR002",
            Valor = 200.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        };

        var eventoExistente = new EventoLog
        {
            Id = 1,
            IdTransacao = idTransacao,
            IdContrato = "CTR002",
            Valor = 200.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso",
            Processado = true
        };

        _repositoryMock.Setup(x => x.GetByIdTransacaoAsync(idTransacao, It.IsAny<CancellationToken>()))
            .ReturnsAsync(eventoExistente);

        var response = await _service.ProcessarWebhookAsync(request);

        Assert.NotNull(response);
        Assert.True(response.Sucesso);
        Assert.Contains("já processado", response.Mensagem);
    }

    [Fact]
    public async Task ListarEventos_DeveRetornarTodosEventos()
    {
        var eventos = new List<EventoLog>
        {
            new EventoLog { Id = 1, IdTransacao = "TRX001", IdContrato = "CTR001", Valor = 100, Status = "Sucesso" },
            new EventoLog { Id = 2, IdTransacao = "TRX002", IdContrato = "CTR002", Valor = 200, Status = "Sucesso" }
        };

        _repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(eventos);

        var resultado = await _service.ListarEventosAsync();

        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count());
    }

    [Fact]
    public async Task FiltrarPorStatus_DeveRetornarEventosFiltrados()
    {
        var status = "Sucesso";
        var eventos = new List<EventoLog>
        {
            new EventoLog { Id = 1, IdTransacao = "TRX001", IdContrato = "CTR001", Valor = 100, Status = "Sucesso" }
        };

        _repositoryMock.Setup(x => x.GetByStatusAsync(status, It.IsAny<CancellationToken>()))
            .ReturnsAsync(eventos);

        var resultado = await _service.FiltrarPorStatusAsync(status);

        Assert.NotNull(resultado);
        Assert.Single(resultado);
    }

    [Fact]
    public async Task FiltrarPorContrato_DeveRetornarEventosFiltrados()
    {
        var idContrato = "CTR001";
        var eventos = new List<EventoLog>
        {
            new EventoLog { Id = 1, IdTransacao = "TRX001", IdContrato = "CTR001", Valor = 100, Status = "Sucesso" }
        };

        _repositoryMock.Setup(x => x.GetByIdContratoAsync(idContrato, It.IsAny<CancellationToken>()))
            .ReturnsAsync(eventos);

        var resultado = await _service.FiltrarPorContratoAsync(idContrato);

        Assert.NotNull(resultado);
        Assert.Single(resultado);
    }
}

public class WebhookValidatorTests
{
    private readonly WebhookPagamentoValidator _validator;

    public WebhookValidatorTests()
    {
        _validator = new WebhookPagamentoValidator();
    }

    [Fact]
    public async Task Validar_ComDadosValidos_DevePassar()
    {
        var request = new WebhookPagamentoRequest
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow.AddDays(-1),
            Status = "Sucesso"
        };

        var resultado = await _validator.ValidateAsync(request);

        Assert.True(resultado.IsValid);
    }

    [Fact]
    public async Task Validar_ComIdTransacaoVazio_DeveFalhar()
    {
        var request = new WebhookPagamentoRequest
        {
            IdTransacao = "",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        };

        var resultado = await _validator.ValidateAsync(request);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.PropertyName == "IdTransacao");
    }

    [Fact]
    public async Task Validar_ComValorNegativo_DeveFalhar()
    {
        var request = new WebhookPagamentoRequest
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = -100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        };

        var resultado = await _validator.ValidateAsync(request);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.PropertyName == "Valor");
    }

    [Fact]
    public async Task Validar_ComStatusInvalido_DeveFalhar()
    {
        var request = new WebhookPagamentoRequest
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Pendente"
        };

        var resultado = await _validator.ValidateAsync(request);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.PropertyName == "Status");
    }
}

public class IntegrationTests
{
    private readonly WebhookPagamentosContext _context;
    private readonly IEventoLogRepository _repository;

    public IntegrationTests()
    {
        var options = new DbContextOptionsBuilder<WebhookPagamentosContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new WebhookPagamentosContext(options);
        _repository = new Infrastructure.Repositories.EventoLogRepository(_context);
    }

    [Fact]
    public async Task AdicionarEvento_DeveSerPersistido()
    {
        var evento = new EventoLog
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso",
            Processado = false
        };

        await _repository.AddAsync(evento);
        await _repository.SaveChangesAsync();

        var recuperado = await _repository.GetByIdTransacaoAsync("TRX001");

        Assert.NotNull(recuperado);
        Assert.Equal("TRX001", recuperado.IdTransacao);
        Assert.Equal(100.00m, recuperado.Valor);
    }

    [Fact]
    public async Task BuscarPorContrato_DeveRetornarEventosFiltrados()
    {
        await _repository.AddAsync(new EventoLog
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        });

        await _repository.AddAsync(new EventoLog
        {
            IdTransacao = "TRX002",
            IdContrato = "CTR001",
            Valor = 200.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        });

        await _repository.AddAsync(new EventoLog
        {
            IdTransacao = "TRX003",
            IdContrato = "CTR002",
            Valor = 300.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        });

        await _repository.SaveChangesAsync();

        var resultado = await _repository.GetByIdContratoAsync("CTR001");

        Assert.Equal(2, resultado.Count());
    }

    [Fact]
    public async Task BuscarPorStatus_DeveRetornarEventosFiltrados()
    {
        await _repository.AddAsync(new EventoLog
        {
            IdTransacao = "TRX001",
            IdContrato = "CTR001",
            Valor = 100.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Sucesso"
        });

        await _repository.AddAsync(new EventoLog
        {
            IdTransacao = "TRX002",
            IdContrato = "CTR002",
            Valor = 200.00m,
            DataPagamento = DateTime.UtcNow,
            Status = "Erro"
        });

        await _repository.SaveChangesAsync();

        var resultado = await _repository.GetByStatusAsync("Sucesso");

        Assert.Single(resultado);
        Assert.Equal("Sucesso", resultado.First().Status);
    }
}
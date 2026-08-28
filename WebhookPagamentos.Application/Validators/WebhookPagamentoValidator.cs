namespace WebhookPagamentos.Application.Validators;

using DTOs;
using FluentValidation;

public class WebhookPagamentoValidator : AbstractValidator<WebhookPagamentoRequest>
{
    public WebhookPagamentoValidator()
    {
        RuleFor(x => x.IdTransacao)
            .NotEmpty().WithMessage("IdTransacao é obrigatório")
            .MaximumLength(50).WithMessage("IdTransacao não pode ter mais de 50 caracteres");

        RuleFor(x => x.IdContrato)
            .NotEmpty().WithMessage("IdContrato é obrigatório")
            .MaximumLength(50).WithMessage("IdContrato não pode ter mais de 50 caracteres");

        RuleFor(x => x.Valor)
            .GreaterThan(0).WithMessage("Valor deve ser maior que zero");

        RuleFor(x => x.DataPagamento)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("DataPagamento não pode ser no futuro");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório")
            .Must(s => s == "Sucesso" || s == "Erro").WithMessage("Status deve ser 'Sucesso' ou 'Erro'");
    }
}

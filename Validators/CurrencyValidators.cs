using FluentValidation;
using CurrencyApi.DTOs;

namespace CurrencyApi.Validators;

public class CreateCurrencyValidator : AbstractValidator<CreateCurrencyRequest>
{
    public CreateCurrencyValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de moneda es requerido");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de moneda es requerido");

        RuleFor(x => x.RateToBase)
            .GreaterThan(0).WithMessage("La tasa de cambio debe ser mayor a 0");
    }
}

public class ConvertCurrencyValidator : AbstractValidator<ConvertCurrencyRequest>
{
    public ConvertCurrencyValidator()
    {
        RuleFor(x => x.FromCurrencyCode)
            .NotEmpty().WithMessage("El código de moneda origen es requerido");

        RuleFor(x => x.ToCurrencyCode)
            .NotEmpty().WithMessage("El código de moneda destino es requerido");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto debe ser mayor a 0");
    }
}

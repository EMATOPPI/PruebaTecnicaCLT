using FluentValidation;
using CurrencyApi.DTOs;

namespace CurrencyApi.Validators;

public class CreateAddressValidator : AbstractValidator<CreateAddressRequest>
{
    public CreateAddressValidator()
    {
        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("La calle es requerida");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("La ciudad es requerida");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("El país es requerido");
    }
}

public class UpdateAddressValidator : AbstractValidator<UpdateAddressRequest>
{
    public UpdateAddressValidator()
    {
    }
}

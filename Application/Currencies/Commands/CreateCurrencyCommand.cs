using CurrencyApi.Data;
using CurrencyApi.DTOs;
using CurrencyApi.Models;

namespace CurrencyApi.Application.Currencies.Commands;

public record CreateCurrencyCommand(CreateCurrencyRequest Request);

public class CreateCurrencyHandler
{
    private readonly AppDbContext _context;

    public CreateCurrencyHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CurrencyResponse> Handle(CreateCurrencyCommand command)
    {
        var currency = new Currency
        {
            Code = command.Request.Code,
            Name = command.Request.Name,
            RateToBase = command.Request.RateToBase
        };

        _context.Currencies.Add(currency);
        await _context.SaveChangesAsync();

        return new CurrencyResponse(
            currency.Id,
            currency.Code,
            currency.Name,
            currency.RateToBase
        );
    }
}

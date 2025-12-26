using CurrencyApi.Data;
using CurrencyApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApi.Application.Currencies.Commands;

public record ConvertCurrencyCommand(ConvertCurrencyRequest Request);

public class ConvertCurrencyHandler
{
    private readonly AppDbContext _context;

    public ConvertCurrencyHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ConvertCurrencyResponse?> Handle(ConvertCurrencyCommand command)
    {
        var fromCurrency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.Code == command.Request.FromCurrencyCode);

        var toCurrency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.Code == command.Request.ToCurrencyCode);

        if (fromCurrency == null || toCurrency == null)
            return null;

        // Convert to base first, then to target currency
        var baseAmount = command.Request.Amount * fromCurrency.RateToBase;
        var convertedAmount = baseAmount / toCurrency.RateToBase;

        return new ConvertCurrencyResponse(
            fromCurrency.Code,
            toCurrency.Code,
            command.Request.Amount,
            convertedAmount
        );
    }
}

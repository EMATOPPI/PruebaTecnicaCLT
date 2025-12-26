using CurrencyApi.Data;
using CurrencyApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApi.Application.Currencies.Queries;

public record GetCurrenciesQuery();

public class GetCurrenciesHandler
{
    private readonly AppDbContext _context;

    public GetCurrenciesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CurrencyResponse>> Handle(GetCurrenciesQuery query)
    {
        var currencies = await _context.Currencies.ToListAsync();

        return currencies.Select(c => new CurrencyResponse(
            c.Id,
            c.Code,
            c.Name,
            c.RateToBase
        )).ToList();
    }
}

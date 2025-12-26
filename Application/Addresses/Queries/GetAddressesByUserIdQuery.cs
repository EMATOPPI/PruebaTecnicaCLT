using CurrencyApi.Data;
using CurrencyApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApi.Application.Addresses.Queries;

public record GetAddressesByUserIdQuery(int UserId);

public class GetAddressesByUserIdHandler
{
    private readonly AppDbContext _context;

    public GetAddressesByUserIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AddressResponse>> Handle(GetAddressesByUserIdQuery query)
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == query.UserId)
            .ToListAsync();

        return addresses.Select(a => new AddressResponse(
            a.Id,
            a.UserId,
            a.Street,
            a.City,
            a.Country,
            a.ZipCode
        )).ToList();
    }
}

using CurrencyApi.Data;
using CurrencyApi.DTOs;
using CurrencyApi.Models;

namespace CurrencyApi.Application.Addresses.Commands;

public record CreateAddressCommand(int UserId, CreateAddressRequest Request);

public class CreateAddressHandler
{
    private readonly AppDbContext _context;

    public CreateAddressHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AddressResponse?> Handle(CreateAddressCommand command)
    {
        var user = await _context.Users.FindAsync(command.UserId);

        if (user == null)
            return null;

        var address = new Address
        {
            UserId = command.UserId,
            Street = command.Request.Street,
            City = command.Request.City,
            Country = command.Request.Country,
            ZipCode = command.Request.ZipCode
        };

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();

        return new AddressResponse(
            address.Id,
            address.UserId,
            address.Street,
            address.City,
            address.Country,
            address.ZipCode
        );
    }
}

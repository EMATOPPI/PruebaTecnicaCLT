using CurrencyApi.Data;
using CurrencyApi.DTOs;

namespace CurrencyApi.Application.Addresses.Commands;

public record UpdateAddressCommand(int Id, UpdateAddressRequest Request);

public class UpdateAddressHandler
{
    private readonly AppDbContext _context;

    public UpdateAddressHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AddressResponse?> Handle(UpdateAddressCommand command)
    {
        var address = await _context.Addresses.FindAsync(command.Id);

        if (address == null)
            return null;

        if (!string.IsNullOrEmpty(command.Request.Street))
            address.Street = command.Request.Street;

        if (!string.IsNullOrEmpty(command.Request.City))
            address.City = command.Request.City;

        if (!string.IsNullOrEmpty(command.Request.Country))
            address.Country = command.Request.Country;

        if (command.Request.ZipCode != null)
            address.ZipCode = command.Request.ZipCode;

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

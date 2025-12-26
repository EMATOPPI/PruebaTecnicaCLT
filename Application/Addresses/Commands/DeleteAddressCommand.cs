using CurrencyApi.Data;

namespace CurrencyApi.Application.Addresses.Commands;

public record DeleteAddressCommand(int Id);

public class DeleteAddressHandler
{
    private readonly AppDbContext _context;

    public DeleteAddressHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteAddressCommand command)
    {
        var address = await _context.Addresses.FindAsync(command.Id);

        if (address == null)
            return false;

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();

        return true;
    }
}

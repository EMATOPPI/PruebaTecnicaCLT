using CurrencyApi.Data;

namespace CurrencyApi.Application.Users.Commands;

public record DeleteUserCommand(int Id);

public class DeleteUserHandler
{
    private readonly AppDbContext _context;

    public DeleteUserHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteUserCommand command)
    {
        var user = await _context.Users.FindAsync(command.Id);

        if (user == null)
            return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return true;
    }
}

using CurrencyApi.Data;
using CurrencyApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApi.Application.Users.Commands;

public record UpdateUserCommand(int Id, UpdateUserRequest Request);

public class UpdateUserHandler
{
    private readonly AppDbContext _context;

    public UpdateUserHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse?> Handle(UpdateUserCommand command)
    {
        var user = await _context.Users.FindAsync(command.Id);

        if (user == null)
            return null;

        if (!string.IsNullOrEmpty(command.Request.Name))
            user.Name = command.Request.Name;

        if (!string.IsNullOrEmpty(command.Request.Email))
            user.Email = command.Request.Email;

        if (command.Request.IsActive.HasValue)
            user.IsActive = command.Request.IsActive.Value;

        await _context.SaveChangesAsync();

        return new UserResponse(user.Id, user.Name, user.Email, user.IsActive);
    }
}

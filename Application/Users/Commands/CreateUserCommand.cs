using CurrencyApi.Data;
using CurrencyApi.DTOs;
using CurrencyApi.Models;

namespace CurrencyApi.Application.Users.Commands;

public record CreateUserCommand(CreateUserRequest Request);

public class CreateUserHandler
{
    private readonly AppDbContext _context;

    public CreateUserHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse> Handle(CreateUserCommand command)
    {
        var user = new User
        {
            Name = command.Request.Name,
            Email = command.Request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.Request.Password),
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserResponse(user.Id, user.Name, user.Email, user.IsActive);
    }
}

using CurrencyApi.Data;
using CurrencyApi.DTOs;

namespace CurrencyApi.Application.Users.Queries;

public record GetUserByIdQuery(int Id);

public class GetUserByIdHandler
{
    private readonly AppDbContext _context;

    public GetUserByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse?> Handle(GetUserByIdQuery query)
    {
        var user = await _context.Users.FindAsync(query.Id);

        if (user == null)
            return null;

        return new UserResponse(user.Id, user.Name, user.Email, user.IsActive);
    }
}

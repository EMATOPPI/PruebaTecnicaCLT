using CurrencyApi.Data;
using CurrencyApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApi.Application.Users.Queries;

public record GetUsersQuery(bool? IsActive = null);

public class GetUsersHandler
{
    private readonly AppDbContext _context;

    public GetUsersHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserResponse>> Handle(GetUsersQuery query)
    {
        var usersQuery = _context.Users.AsQueryable();

        if (query.IsActive.HasValue)
        {
            usersQuery = usersQuery.Where(u => u.IsActive == query.IsActive.Value);
        }

        var users = await usersQuery.ToListAsync();

        return users.Select(u => new UserResponse(u.Id, u.Name, u.Email, u.IsActive)).ToList();
    }
}

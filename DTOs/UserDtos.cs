namespace CurrencyApi.DTOs;

public record CreateUserRequest(
    string Name,
    string Email,
    string Password
);

public record UpdateUserRequest(
    string? Name,
    string? Email,
    bool? IsActive
);

public record UserResponse(
    int Id,
    string Name,
    string Email,
    bool IsActive
);

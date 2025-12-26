namespace CurrencyApi.DTOs;

public record CreateAddressRequest(
    string Street,
    string City,
    string Country,
    string? ZipCode
);

public record UpdateAddressRequest(
    string? Street,
    string? City,
    string? Country,
    string? ZipCode
);

public record AddressResponse(
    int Id,
    int UserId,
    string Street,
    string City,
    string Country,
    string? ZipCode
);

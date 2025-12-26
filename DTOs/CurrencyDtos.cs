namespace CurrencyApi.DTOs;

public record CreateCurrencyRequest(
    string Code,
    string Name,
    decimal RateToBase
);

public record CurrencyResponse(
    int Id,
    string Code,
    string Name,
    decimal RateToBase
);

public record ConvertCurrencyRequest(
    string FromCurrencyCode,
    string ToCurrencyCode,
    decimal Amount
);

public record ConvertCurrencyResponse(
    string FromCurrency,
    string ToCurrency,
    decimal OriginalAmount,
    decimal ConvertedAmount
);

using Microsoft.EntityFrameworkCore;
using FluentValidation;
using CurrencyApi.Data;
using CurrencyApi.DTOs;
using CurrencyApi.Middleware;
using CurrencyApi.Validators;
using CurrencyApi.Application.Users.Commands;
using CurrencyApi.Application.Users.Queries;
using CurrencyApi.Application.Addresses.Commands;
using CurrencyApi.Application.Addresses.Queries;
using CurrencyApi.Application.Currencies.Commands;
using CurrencyApi.Application.Currencies.Queries;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Configure SQLite Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register FluentValidation validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

// Register CQRS Handlers - Users
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<UpdateUserHandler>();
builder.Services.AddScoped<DeleteUserHandler>();
builder.Services.AddScoped<GetUsersHandler>();
builder.Services.AddScoped<GetUserByIdHandler>();

// Register CQRS Handlers - Addresses
builder.Services.AddScoped<CreateAddressHandler>();
builder.Services.AddScoped<UpdateAddressHandler>();
builder.Services.AddScoped<DeleteAddressHandler>();
builder.Services.AddScoped<GetAddressesByUserIdHandler>();

// Register CQRS Handlers - Currencies
builder.Services.AddScoped<CreateCurrencyHandler>();
builder.Services.AddScoped<ConvertCurrencyHandler>();
builder.Services.AddScoped<GetCurrenciesHandler>();

var app = builder.Build();

// Apply migrations automatically
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Use API Key Middleware
app.UseMiddleware<ApiKeyMiddleware>();

// ========== USER ENDPOINTS ==========

// POST /users - Create user
app.MapPost("/users", async (
    CreateUserRequest request,
    CreateUserHandler handler,
    IValidator<CreateUserRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    try
    {
        var result = await handler.Handle(new CreateUserCommand(request));
        return Results.Created($"/users/{result.Id}", result);
    }
    catch (DbUpdateException)
    {
        return Results.Conflict("Ya existe un usuario con este email");
    }
});

// GET /users - List users
app.MapGet("/users", async (
    GetUsersHandler handler,
    bool? isActive) =>
{
    var result = await handler.Handle(new GetUsersQuery(isActive));
    return Results.Ok(result);
});

// GET /users/{id} - Get user by ID
app.MapGet("/users/{id}", async (
    int id,
    GetUserByIdHandler handler) =>
{
    var result = await handler.Handle(new GetUserByIdQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
});

// PUT /users/{id} - Update user
app.MapPut("/users/{id}", async (
    int id,
    UpdateUserRequest request,
    UpdateUserHandler handler,
    IValidator<UpdateUserRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    var result = await handler.Handle(new UpdateUserCommand(id, request));
    return result is not null ? Results.Ok(result) : Results.NotFound();
});

// DELETE /users/{id} - Delete user
app.MapDelete("/users/{id}", async (
    int id,
    DeleteUserHandler handler) =>
{
    var result = await handler.Handle(new DeleteUserCommand(id));
    return result ? Results.NoContent() : Results.NotFound();
});

// ========== ADDRESS ENDPOINTS ==========

// POST /users/{userId}/addresses - Create address for user
app.MapPost("/users/{userId}/addresses", async (
    int userId,
    CreateAddressRequest request,
    CreateAddressHandler handler,
    IValidator<CreateAddressRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    var result = await handler.Handle(new CreateAddressCommand(userId, request));
    return result is not null
        ? Results.Created($"/addresses/{result.Id}", result)
        : Results.NotFound("Usuario no encontrado");
});

// GET /users/{userId}/addresses - List addresses for user
app.MapGet("/users/{userId}/addresses", async (
    int userId,
    GetAddressesByUserIdHandler handler) =>
{
    var result = await handler.Handle(new GetAddressesByUserIdQuery(userId));
    return Results.Ok(result);
});

// PUT /addresses/{id} - Update address
app.MapPut("/addresses/{id}", async (
    int id,
    UpdateAddressRequest request,
    UpdateAddressHandler handler,
    IValidator<UpdateAddressRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    var result = await handler.Handle(new UpdateAddressCommand(id, request));
    return result is not null ? Results.Ok(result) : Results.NotFound();
});

// DELETE /addresses/{id} - Delete address
app.MapDelete("/addresses/{id}", async (
    int id,
    DeleteAddressHandler handler) =>
{
    var result = await handler.Handle(new DeleteAddressCommand(id));
    return result ? Results.NoContent() : Results.NotFound();
});

// ========== CURRENCY ENDPOINTS ==========

// GET /currencies - List all currencies
app.MapGet("/currencies", async (GetCurrenciesHandler handler) =>
{
    var result = await handler.Handle(new GetCurrenciesQuery());
    return Results.Ok(result);
});

// POST /currencies - Create currency
app.MapPost("/currencies", async (
    CreateCurrencyRequest request,
    CreateCurrencyHandler handler,
    IValidator<CreateCurrencyRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    try
    {
        var result = await handler.Handle(new CreateCurrencyCommand(request));
        return Results.Created($"/currencies/{result.Id}", result);
    }
    catch (DbUpdateException)
    {
        return Results.Conflict("Ya existe una moneda con este código");
    }
});

// POST /currency/convert - Convert currency
app.MapPost("/currency/convert", async (
    ConvertCurrencyRequest request,
    ConvertCurrencyHandler handler,
    IValidator<ConvertCurrencyRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return Results.BadRequest(validationResult.Errors);

    var result = await handler.Handle(new ConvertCurrencyCommand(request));
    return result is not null
        ? Results.Ok(result)
        : Results.NotFound("Uno o ambos códigos de moneda no encontrados");
});

app.Run();

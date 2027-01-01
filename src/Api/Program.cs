using Dapper;
using Microsoft.OpenApi.Models;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=matchmaking;Username=app;Password=local_dev_only";
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Matchmaking Engine API",
        Version = "v1"
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", async (NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    var version = await conn.ExecuteScalarAsync<string>("SELECT version();");
    return Results.Ok(new { database = version });
}).WithTags("Health");

app.Run();
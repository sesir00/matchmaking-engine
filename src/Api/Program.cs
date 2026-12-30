using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=matchmaking;Username=app;Password=local_dev_only";
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));

var app = builder.Build();

app.MapGet("/health", async (NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    var version = await conn.ExecuteScalarAsync<string>("SELECT version();");
    return Results.Ok(new { database = version });
});

app.Run();
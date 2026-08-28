using WebhookPagamentos.Application;
using WebhookPagamentos.Infrastructure;
using WebhookPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var databaseProvider = Environment.GetEnvironmentVariable("DATABASE_PROVIDER") ?? "SqlServer";
var useSqlite = databaseProvider.Equals("SQLite", StringComparison.OrdinalIgnoreCase);
var connectionString = useSqlite
    ? "Data Source=WebhookPagamentos.db"
    : builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=(localdb)\\mssqllocaldb;Database=WebhookPagamentosDb;Trusted_Connection=true;";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString, useSqlite: useSqlite);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<WebhookPagamentosContext>();

    var providerName = context.Database.ProviderName ?? "";
    if (providerName.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) ||
        providerName.Contains("InMemory", StringComparison.OrdinalIgnoreCase))
    {
        context.Database.EnsureCreated();
    }
    else
    {
        context.Database.Migrate();
    }
}

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

namespace WebhookPagamentos.Api
{
    public partial class Program { }
}

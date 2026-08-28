using WebhookPagamentos.Application;
using WebhookPagamentos.Infrastructure;
using WebhookPagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\mssqllocaldb;Database=WebhookPagamentosDb;Trusted_Connection=true;";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString, useSqlite: false);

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

    // Check if using SQL Server (migrations) or SQLite/InMemory (EnsureCreated)
    if (context.Database.IsRelational() && context.Database.ProviderName?.Contains("SqlServer") == true)
    {
        context.Database.Migrate();
    }
    else
    {
        context.Database.EnsureCreated();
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

using Microsoft.EntityFrameworkCore;
using InventoryService.Infrastructure.Data;
using InventoryService.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Use config (works for both local + Docker)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddSingleton<RabbitMQConsumer>();

var app = builder.Build();


// AUTO MIGRATION (CRITICAL)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}


// Start RabbitMQ Consumer
var consumer = app.Services.GetRequiredService<RabbitMQConsumer>();
consumer.Start();

app.Run();
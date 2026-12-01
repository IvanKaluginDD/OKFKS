using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(5002));

var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
                       ?? "Server=localhost;Database=OrdersDb;Uid=root;Pwd=root;";

builder.Services.AddDbContext<OrderServiceDbContext>(options =>
    options.UseMySQL(connectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderServiceDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/api/orders", async (OrderServiceDbContext db) => await db.Orders.ToListAsync());
app.MapGet("/api/orders/{id}", async (int id, OrderServiceDbContext db) => await db.Orders.FindAsync(id));
app.MapPost("/api/orders", async (Order order, OrderServiceDbContext db) => {
    db.Orders.Add(order);
    await db.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.Id}", order);
});
app.MapGet("/api/orders/isalive", () => Results.Ok("OrderService is Alive"));

app.Run();

public class Order
{
    public int Id { get; set; }
    public string Description { get; set; }
}

public class OrderServiceDbContext : DbContext
{
    public OrderServiceDbContext(DbContextOptions<OrderServiceDbContext> options) : base(options) { }
    public DbSet<Order> Orders => Set<Order>();
}
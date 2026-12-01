using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(5001));

var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
                       ?? "Server=localhost;Database=ProductsDb;Uid=root;Pwd=root;";

builder.Services.AddDbContext<ProductServiceDbContext>(options =>
    options.UseMySQL(connectionString));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductServiceDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/api/products", async (ProductServiceDbContext db) => await db.Products.ToListAsync());
app.MapGet("/api/products/{id}", async (int id, ProductServiceDbContext db) => await db.Products.FindAsync(id));
app.MapPost("/api/products", async (Product product, ProductServiceDbContext db) => {
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{product.Id}", product);
});
app.MapGet("/api/products/isalive", () => Results.Ok("ProductService is Alive"));

app.Run();

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class ProductServiceDbContext : DbContext
{
    public ProductServiceDbContext(DbContextOptions<ProductServiceDbContext> options) : base(options) { }
    public DbSet<Product> Products => Set<Product>();
}

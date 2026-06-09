var builder = WebApplication.CreateBuilder(args);

// Comment: Cors handling provided by copilot
const string ClientCorsPolicy = "AllowClientApp";

builder.Services.AddCors(options =>
{
    options.AddPolicy(ClientCorsPolicy, policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Comment : Caching added by copilot
// Server-side output caching: the endpoint handler runs once per expiration
// window, and subsequent requests are served from the cache to reduce load.
const string ProductsCachePolicy = "ProductsCache";

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(ProductsCachePolicy, policy =>
        policy.Expire(TimeSpan.FromMinutes(1))
            .Tag("products"));
});

var app = builder.Build();

app.UseCors(ClientCorsPolicy);

// Must run after UseCors and before the cached endpoints.
app.UseOutputCache();

// Built once at startup and reused for every request rather than
// re-allocated on each call.
Product[] products =
[
    new(1, "Laptop", 1200.50, 25, new Category(101, "Electronics")),
    new(2, "Headphones", 50.00, 100, new Category(102, "Accessories")),
];

app.MapGet("/api/productlist", () => products)
    .CacheOutput(ProductsCachePolicy);

app.Run();

record Product(int Id, string Name, double Price, int Stock, Category Category);

record Category(int Id, string Name);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin() // React app URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/productlist", () =>
{
    var products = new List<Product>
    {
        new Product(1, "Laptop", 1200.50, 25, new Category(101, "Electronics")),
        new Product(2, "Headphones", 50.00, 100, new Category(102, "Accessories"))
    };
    return new { products };
});

app.UseCors();

app.Run();


record Category(int id, string name);
record Product(int id, string name, double price, int stock, Category category);

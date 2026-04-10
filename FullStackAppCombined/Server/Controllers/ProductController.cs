using Microsoft.AspNetCore.Mvc;
using FullStackAppCombined.Shared;

namespace FullStackAppCombined.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;

    public ProductController(ILogger<ProductController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ProductResponse Get()
    {
        return new ProductResponse(new List<Product>
        {
            new Product(1, "Laptop", 1200.50, 25, new Category(101, "Electronics")),
            new Product(2, "Headphones", 50.00, 100, new Category(102, "Accessories"))
        });
    }
}

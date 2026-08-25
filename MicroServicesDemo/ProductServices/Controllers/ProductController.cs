using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductServices.Models;

namespace ProductServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product{ ID=1,Name="Laptop",Price=50000},
                new Product{ ID=2,Name="Smart Phone",Price=40000},
                new Product{ ID=3,Name="Tablet",Price=30000},
            };
            return Ok(products);

        }
    }
}

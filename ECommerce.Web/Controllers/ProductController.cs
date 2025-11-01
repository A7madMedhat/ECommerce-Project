using ECommerce.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        // Get : BaseUrl/api/Product/{id}

        [HttpGet("{id}")]
        public ActionResult<Product> Get(int id)
        {
            var product = new Product
            {
                Id = id,
                Name = "Test"
            };
            return product;
        }

        // GET : BaseUrl/api/Product
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1" },
                new Product { Id = 2, Name = "Product 2" }
            };
            return products;
        }

        [HttpPost]
        // POST : BaseUrl/api/Product
        public ActionResult<Product> Add(Product product)
        {
            // Logic to add the product would go here
            return product;
        }
        [HttpPut]
        // PUT : BaseUrl/api/Product
        public ActionResult<Product> Update(Product product)
        {
            // Logic to update the product would go here
            return product;
        }
        [HttpDelete]
        // DELETE : BaseUrl/api/Product
        public ActionResult<Product> Delete(Product product)
        {
            // Logic to delete the product would go here
            return product;
        }

    }
}

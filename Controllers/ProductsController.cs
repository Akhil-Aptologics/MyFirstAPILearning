using Microsoft.AspNetCore.Mvc;
using MyFirstAPILearning.Models;
using MyFirstAPILearning.Data;

//Import ASP.NET Core MVC classes like ControllerBase, HttpGet, IActionResult.

namespace MyFirstAPILearning.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // GET: api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(ProductStore.Products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = ProductStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
            product.Id = ProductStore.Products.Max(p => p.Id) + 1;
            ProductStore.Products.Add(product);

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Product updatedProduct)
        {
            var product = ProductStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;

            return NoContent();
        }

        // DELETE: api/products/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = ProductStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            ProductStore.Products.Remove(product);

            return NoContent();
        }
    }
}


//using Microsoft.AspNetCore.Mvc;

//namespace MyFirstAPILearning.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ProductsController : ControllerBase
//    {
//        // GET: api/products
//        [HttpGet]
//        public IActionResult GetAppProducts()
//        {
//            var products = new List<object>
//            {
//                new { Id = 1, Name = "Laptop", Price = 999.99 },
//                new { Id = 2, Name = "Mouse", Price = 29.99 }
//            };

//            return Ok(products);
//        }

//        // GET: api/products/1
//        [HttpGet("{id}")]
//        public IActionResult GetProductById(int id)
//        {
//            if (id == 1)
//            {
//                return Ok(new { Id = 1, Name = "Laptop", Price = 999.99});
//            }

//            return NotFound();
//        }

//        // POST: api/products
//        [HttpPost]
//        public IActionResult CreateProduct([FromBody] Product product)
//        {
//            return CreatedAtAction(nameof(GetProductById),
//                new { id = product.Id }, product);
//        }

//        // PUT: api/products/1
//        [HttpPut("{id")]
//        public IActionResult UpdateProduct(int id, [FormBody] Product product)
//        {
//            return NoContent();
//        }

//        // DELETE: api/products/1
//        [HttpDelete("{id}")]
//        public IActionResult DeleteProduct(int id)
//        {
//            return NoContent();
//        }
//    }

//    public class Product
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public decimal Price { get; set; }
//    }
//}
using Microsoft.AspNetCore.Mvc;
using ProductCatalogApi.Models;
using ProductCatalogApi.Services;

namespace ProductCatalogApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retrieves a product by ID using cache-first strategy.
        /// Returns cached result if available, otherwise fetches from repository and caches the result.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            try
            {
                var product = await _service.GetById(id);
                if (product == null) return NotFound();
                return Ok(product);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Creates a new product and invalidates any existing cache entry for that ID.
        /// Returns 409 Conflict if a product with the same ID already exists.
        /// </summary>
        [HttpPost]
        public ActionResult Add(Product product)
        {
            try
            {
                _service.Add(product);
                return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing product and invalidates its cache entry to prevent stale reads.
        /// Returns 404 if the product does not exist, 400 if the ID in the URL does not match the body.
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult Update(int id, Product product)
        {
            if (product.Id != 0 && product.Id != id)
                return BadRequest("ID mismatch");

            try
            {
                _service.Update(id, product);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
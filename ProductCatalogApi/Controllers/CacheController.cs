using Microsoft.AspNetCore.Mvc;
using ProductCatalogApi.Services;

namespace ProductCatalogApi.Controllers
{
    // ========================================
    // Part 4 - Option C: Manual Cache Invalidation Endpoint
    // Allows cache refresh without modifying the product itself.
    // DELETE /api/cache/{id}
    // Nice to havs :)
    // ========================================

    [ApiController]
    [Route("api/cache")]
    public class CacheController : ControllerBase
    {
        private readonly IProductService _service;

        public CacheController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Manually invalidates the cache entry for a specific product ID.
        /// Useful for forcing a cache refresh without modifying the product itself.
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult InvalidateCache(int id)
        {
            try
            {
                _service.RemoveCacheById(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
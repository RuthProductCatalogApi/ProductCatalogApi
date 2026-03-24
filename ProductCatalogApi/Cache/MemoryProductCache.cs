using Microsoft.Extensions.Caching.Memory;
using ProductCatalogApi.Models;

namespace ProductCatalogApi.Cache
{
    public class MemoryProductCache : IProductCache
    {
        private readonly IMemoryCache _cache;
        private static readonly TimeSpan Expiration = TimeSpan.FromMinutes(5);

        public MemoryProductCache(IMemoryCache cache)
        {
            _cache = cache;
        }
        // ========================================
        // Part 4 - Option A: Cache Stampede Prevention
        // Only one request fetches from repository when cache expires.
        // All concurrent requests wait and share the result via GetOrCreateAsync.
        // ========================================
        public async Task<Product?> GetOrCreateAsync(int id, Func<Task<Product?>> factory)
        {
            return await _cache.GetOrCreateAsync(GetKey(id), async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = Expiration;
                var product = await factory();

                if (product == null)
                {
                    return null;
                }

                return product;
            });
        }

        public void Set(Product product)
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = Expiration
            };
            _cache.Set(GetKey(product.Id), product, options);
        }

        public void Remove(int id)
        {
            _cache.Remove(GetKey(id));
        }
     
        private static string GetKey(int id) => $"product:{id}";
    }
}
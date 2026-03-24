using ProductCatalogApi.Models;

namespace ProductCatalogApi.Cache
{
    // ========================================
    // Part 4 - Option B: Distributed Cache Abstraction
    // Service and Controller depend only on this interface, not on IMemoryCache directly.
    // Switching to Redis requires only a new implementation of this interface.
    // ========================================
    public interface IProductCache
    {
        Task<Product?> GetOrCreateAsync(int id, Func<Task<Product?>> factory);
       // Product? Get(int id);
        void Set(Product product);
        void Remove(int id);
    }
}
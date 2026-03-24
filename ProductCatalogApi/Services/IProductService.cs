using ProductCatalogApi.Models;

namespace ProductCatalogApi.Services
{
    public interface IProductService
    {
        Task<Product?> GetById(int id);
        void Add(Product product);
        void Update(int id, Product product);
        void RemoveCacheById(int id);
    }
}
using ProductCatalogApi.Models;

namespace ProductCatalogApi.Repositories
{
    public interface IProductRepository
    {
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
    }
}
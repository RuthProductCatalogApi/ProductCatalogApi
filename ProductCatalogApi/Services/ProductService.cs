using ProductCatalogApi.Cache;
using ProductCatalogApi.Models;
using ProductCatalogApi.Repositories;

namespace ProductCatalogApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IProductCache _cache;

        public ProductService(IProductRepository repository, IProductCache cache)
        {
            _repository = repository;
            _cache = cache;
        }
       
        public async Task<Product?> GetById(int id)
        {
            return await _cache.GetOrCreateAsync(id, () =>
                Task.FromResult(_repository.GetById(id))
            );
        }
       
        public void Add(Product product)
        {
            _repository.Add(product);
        }

        public void Update(int id, Product product)
        {
            _repository.Update(product);
            _cache.Remove(id);

        }

        public void RemoveCacheById(int id)
        {
            _cache.Remove(id);
        }
    }
}
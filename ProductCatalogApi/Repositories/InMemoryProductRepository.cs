using ProductCatalogApi.Models;

namespace ProductCatalogApi.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly Dictionary<int, Product> _products = new();
        private int _nextId = 1;

        public Product? GetById(int id)
        {
            _products.TryGetValue(id, out var product);
            return product;
        }

        public void Add(Product product)
        {
            if (product.Id == 0)
                product.Id = _nextId++;

            if (_products.ContainsKey(product.Id))
                throw new InvalidOperationException($"Product {product.Id} already exists");

            _products[product.Id] = product;
        }

        public void Update(Product product)
        {
            if (!_products.ContainsKey(product.Id))
                throw new InvalidOperationException($"Product {product.Id} not found");

            _products[product.Id] = product;
        }
    }
}
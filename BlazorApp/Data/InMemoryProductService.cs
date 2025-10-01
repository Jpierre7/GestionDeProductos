using System.Collections.Concurrent;

namespace BlazorApp.Data
{
    public class InMemoryProductService : IProductService
    {
        private readonly ConcurrentBag<Product> _products = new ConcurrentBag<Product>();
        private readonly ProductValidator _validator = new ProductValidator();

        public InMemoryProductService()
        {
            // Datos iniciales
            _products.Add(new Product { Name = "Laptop", Price = 1500m, Stock = 3 });
            _products.Add(new Product { Name = "Mouse", Price = 20m, Stock = 15 });
        }

        public Task<List<Product>> GetAsync() => Task.FromResult(_products.ToList());

        public Task<Product> CreateAsync(Product product)
        {
            var errors = _validator.Validate(product);
            if (errors.Any()) throw new ArgumentException(string.Join("; ", errors));
            _products.Add(product);
            return Task.FromResult(product);
        }
    }
}

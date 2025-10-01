using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BlazorApp.Data
{
    public class MongoProductService : IProductService
    {
        private readonly IMongoCollection<Product> _products;
        private readonly ProductValidator _validator = new ProductValidator();

        public MongoProductService(IOptions<ProductDatabaseSettings> options)
        {
            var settings = options.Value;
            var client = new MongoClient(settings.ConnectionString);
            var db = client.GetDatabase(settings.DatabaseName);
            _products = db.GetCollection<Product>(settings.CollectionName);
        }

        public async Task<List<Product>> GetAsync() => await _products.Find(p => true).ToListAsync();

        public async Task<Product> CreateAsync(Product product)
        {
            var errors = _validator.Validate(product);
            if (errors.Any()) throw new ArgumentException(string.Join("; ", errors));
            await _products.InsertOneAsync(product);
            return product;
        }
    }
}

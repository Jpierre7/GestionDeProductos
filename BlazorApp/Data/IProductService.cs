using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlazorApp.Data
{
    public interface IProductService
    {
        Task<List<Product>> GetAsync();
        Task<Product> CreateAsync(Product product);
    }
}

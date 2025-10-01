using Xunit;
using BlazorApp.Data;

namespace Tests
{
    public class ValidatorTests
    {
        [Fact]
        public void ProductValidator_DetectsInvalidPriceAndName()
        {
            var validator = new ProductValidator();
            var product = new Product { Name = "", Price = -5, Stock = 10 };
            var errors = validator.Validate(product);
            Assert.Contains("El nombre no puede estar vacío.", errors);
            Assert.Contains("El precio debe ser mayor que 0.", errors);
        }

        [Fact]
        public void ProductValidator_AllowsValidProduct()
        {
            var validator = new ProductValidator();
            var product = new Product { Name = "Laptop", Price = 1200m, Stock = 5 };
            var errors = validator.Validate(product);
            Assert.Empty(errors);
        }
    }
}

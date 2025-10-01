using System.Collections.Generic;

namespace BlazorApp.Data
{
    public class ProductValidator
    {
        public List<string> Validate(Product product)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(product.Name))
                errors.Add("El nombre no puede estar vacío.");
            if (product.Price <= 0)
                errors.Add("El precio debe ser mayor que 0.");
            if (product.Stock < 0)
                errors.Add("El stock no puede ser negativo.");
            return errors;
        }
    }
}

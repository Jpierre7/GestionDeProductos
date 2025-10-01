namespace BlazorApp.Data
{
    public class ProductDatabaseSettings
    {
        public string ConnectionString { get; set; } = "mongodb://localhost:27017";
        public string DatabaseName { get; set; } = "ProductDb";
        public string CollectionName { get; set; } = "Products";
    }
}

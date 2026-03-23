using StoreApp.Models;

namespace StoreApp.Abstractions.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> ListProductsAsync();
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
   
    }
}
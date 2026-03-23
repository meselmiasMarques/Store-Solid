
using StoreApp.Models;

namespace StoreApp.Abstractions.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);  
        Task UpdateProductAsync(Product product);
    }
}
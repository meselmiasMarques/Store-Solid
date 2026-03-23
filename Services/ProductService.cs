using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using StoreApp.Abstractions;
using StoreApp.Abstractions.Repositories;
using StoreApp.Abstractions.Services;
using StoreApp.Models;

namespace StoreApp.Services
{
    public class ProductService(IProductRepository repository, IUnitOfWork unitOfWork) : IProductService
    {
        public async Task AddProductAsync(Product product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0)
                Console.WriteLine("Invalid product data.");

            await repository.AddProductAsync(product);
            await unitOfWork.SaveChangesAsync();
        }

       

        public async Task<Product> GetProductByIdAsync(int id)
        {
            var product = await repository.GetProductByIdAsync(id);
            if (product == null)
            {
                Console.WriteLine($"Product with ID {id} not found.");
                return null;
            }
            return product;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            var products = await repository.ListProductsAsync();
            if (products == null || !products.Any())
            {
                Console.WriteLine("No products found.");
                return Enumerable.Empty<Product>();
            }
            return products;
        }

        public async Task UpdateProductAsync(Product product)
        {
           var existingProduct = await repository.GetProductByIdAsync(product.Id);
            if (existingProduct == null)
            {
                Console.WriteLine($"Product with ID {product.Id} not found.");
                return;
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;

            await repository.UpdateProductAsync(existingProduct);
            await unitOfWork.SaveChangesAsync();
        }
    }
}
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
    public class CategoryService(
        ICategoryRepository repository, 
        IUnitOfWork unitOfWork) : ICategoryService
    {
        public async Task AddCategoryAsync(Category category)
        {
            if(category == null || string.IsNullOrWhiteSpace(category.Name))
            {
                Console.WriteLine("Invalid category data.");
                return;
            }
            await repository.AddCategoryAsync(category);
            await unitOfWork.SaveChangesAsync();
            
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await repository.GetCategoryByIdAsync(id);
            if (category == null)
            {
                Console.WriteLine($"Category with ID {id} not found.");
                return;
            }
            await repository.DeleteCategoryAsync(category);
    
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
           var categories = await repository.ListCategoriesAsync();
            if (categories == null || !categories.Any())
            {
                Console.WriteLine("No categories found.");
                return Enumerable.Empty<Category>();
            }
            return categories;
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            var category = await repository.GetCategoryByIdAsync(id);
            if (category == null)            {
                Console.WriteLine($"Category with ID {id} not found.");
                return null;
            }
            return category;

        }

        public async Task UpdateCategoryAsync(Category category)
        {
           var existingCategory  = await repository.GetCategoryByIdAsync(category.Id);
            if (existingCategory == null)
            {
                Console.WriteLine($"Category with ID {category.Id} not found.");
                return;
            }

            existingCategory.Name = category.Name;

            await repository.UpdateCategoryAsync(existingCategory);
          
        }
    }
}
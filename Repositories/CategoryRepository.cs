using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StoreApp.Abstractions.Repositories;
using StoreApp.Data;
using StoreApp.Models;

namespace StoreApp.Repositories
{
    public class CategoryRepository(AppDbContext context) : ICategoryRepository
    {
        public async Task AddCategoryAsync(Category category)
        {
            context.Categories.Add(category);
        }

        public async Task DeleteCategoryAsync(Category category)
        {
            context.Categories.Remove(category);
        }

        public async Task<Category?> GetCategoryByIdAsync(int id) 
            => await context.Categories.FirstOrDefaultAsync(c => c.Id == id);

        public async Task<IEnumerable<Category>> ListCategoriesAsync()
            => await context.Categories.ToListAsync();

        public async Task UpdateCategoryAsync(Category category)
            => context.Categories.Update(category);
    }
}
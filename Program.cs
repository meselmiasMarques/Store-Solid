using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.Abstractions;
using StoreApp.Abstractions.Repositories;
using StoreApp.Abstractions.Screen;
using StoreApp.Abstractions.Services;
using StoreApp.Data;
using StoreApp.MenuScreen;
using StoreApp.Models;
using StoreApp.Repositories;
using StoreApp.Services;
using StoreApp.UnitOfWork;

internal class Program
{
    private static void Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseSqlite("Data Source=storeapp.db");
        });

        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IUnitOfWork, UnitOfWork>();

        services.AddTransient<IProductService, ProductService>();
        services.AddTransient<ICategoryService, CategoryService>();

        services.AddScoped<IMainMenu, Menu>();
        //services.AddScoped<IProductScreen, ProductScreen>();
        services.AddScoped<ICategoryScreen, CategoryScreen>();

        var serviceProvider = services.BuildServiceProvider();

        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Cria o banco se ele não existir
        dbContext.Database.EnsureCreated();

        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var categoryRepository = scope.ServiceProvider.GetRequiredService<ICategoryRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var mainMenu = scope.ServiceProvider.GetRequiredService<IMainMenu>();

     

        Console.WriteLine("Serviços registrados com sucesso.");

        mainMenu.Show();
    }
}
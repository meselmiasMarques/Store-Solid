using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StoreApp.Abstractions.Screen;
using StoreApp.Abstractions.Services;
using StoreApp.Models;

namespace StoreApp.MenuScreen
{
    public class CategoryScreen(ICategoryService service) : ICategoryScreen
    {
        private readonly ICategoryService _service = service;

        public async Task Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== CATEGORIAS ===");
                Console.WriteLine("1 - Listar");
                Console.WriteLine("2 - Criar");
                Console.WriteLine("3 - Editar");
                Console.WriteLine("4 - Excluir");
                Console.WriteLine("0 - Voltar");
                Console.Write("Escolha uma opção: ");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                       await ListAll();
                        break;
                    case "2":
                        
                       await Create();
                        break;
                    case "3":
                       // Update();
                        break;
                    case "4":
                       // Delete();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        //Pause();
                        break;
            }
        }
    }

        private async Task Create()
        {
            Console.Clear();
            Console.Write("Digite o nome da categoria: ");
            string name = Console.ReadLine();
            var category = new Category { Name = name };

           await service.AddCategoryAsync(category);
           
            Console.WriteLine("Categoria adicionada com sucesso!");
            //Pause();
        }

        private async Task ListAll()
        {
            Console.Clear();
            var categories = await service.GetCategoriesAsync();
            if (categories == null || !categories.Any())
            {
                Console.WriteLine("Nenhuma categoria encontrada.");
                //Pause();
                return;
            }

            Console.WriteLine("=== CATEGORIAS ===");
            foreach (var category in categories)
            {
                Console.WriteLine($"ID: {category.Id} - Nome: {category.Name}");
            }

            Console.ReadKey();
            //Pause();
        }
    }
}
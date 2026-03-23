

using StoreApp.Abstractions;
using StoreApp.Abstractions.Screen;
using StoreApp.Abstractions.Services;

namespace StoreApp.MenuScreen
{
    public class Menu(ICategoryScreen categoryScreen) : IMainMenu
    {
       
        public void Show()
        {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== MENU PRINCIPAL ===");
                    Console.WriteLine("1 - Gerenciar Produtos");
                    Console.WriteLine("2 - Gerenciar Categorias");
                    Console.WriteLine("0 - Sair");
                    Console.Write("Escolha uma opção: ");
    
                    var option = Console.ReadLine();
    
                    switch (option)
                    {
                        case "1":
                            // Chamar a tela de produtos
                            break;
                        case "2":
                           categoryScreen.Show();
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
    }



}

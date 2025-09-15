using TP04_EDD2.Models;

namespace TP04_EDD2.Views;

public class Menu
{
    public OptionHandler Handler { get; set; }

    public Menu()
    {
        Handler = new OptionHandler();
    }
    
    public void Init()
    {
        while (true)
        {
            Options();
        }
    }

    private void Options()
    {
        Console.Clear();
        Console.WriteLine("===MENU RESTAURANTE===\n");
        Console.WriteLine("0. Sair");
        Console.WriteLine("1. Criar novo pedido");
        Console.WriteLine("2. Adicionar item ao pedido");
        Console.WriteLine("3. Remover item do pedido");
        Console.WriteLine("4. Consultar pedidos");
        Console.WriteLine("5. Cancelar pedido");
        Console.WriteLine("6. Listar todos os pedidos");
        Console.Write("Insira o número da opção: ");
        var select = Console.ReadLine();

        if (int.TryParse(select, out var option))
        {
            SelectOption(option);
        }
        else
        {
            Console.WriteLine("Opção inválida. Por favor insira um valor válido.");
        }
        Console.Write("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
    
    private void SelectOption(int option)
    {
        switch (option)
        {
            case 0: Environment.Exit(0); break;
            case 1: Handler.AddOrder(); break;
            case 2: Handler.AddItem(); break;
            case 3: Handler.RemoveItem(); break;
            case 4: Handler.FindOrder(); break;
            case 5: Handler.CancelOrder(); break;
            case 6: Handler.ShowOrders(); break;
            default: Console.WriteLine("Opção inválida. Por favor insira um valor válido."); break;
        }
    }
}
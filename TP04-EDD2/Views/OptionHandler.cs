using TP04_EDD2.Models;

namespace TP04_EDD2.Views;

public class OptionHandler
{
    public Restaurant Restaurant { get; set; } = new();

    public void AddOrder()
    {
        Console.WriteLine($"== ADICIONANDO PEDIDO: {Restaurant.NextOrder} ==");
        Console.Write("Insira o nome do cliente: ");
        var clientName = Console.ReadLine();
        
        if(Restaurant.AddOrder(new Order(clientName)))
        {
            Console.WriteLine("Pedido adicionado com sucesso.");
        }
        else
        {
            Console.WriteLine("Erro ao adicionar o pedido.");
            Console.WriteLine($"Contacte o gerente.");
        }
    }

    public void AddItem()
    {
        Console.WriteLine("== ADICIONANDO ITEM A UM PEDIDO ==");
        var pedido = SearchOrder();
        if (pedido.IsEmpty())
        {
            Console.WriteLine($"ERRO: Pedido não encontrado.");
            return;
        }
        
        Console.Write("Insira a descrição do item: ");
        string itemDescription = Console.ReadLine();
        double itemPrice = ReadDouble("Insira o valor do item: R$ ");
        var novoItem = new Item(-1, itemDescription, itemPrice);
        
        if (pedido.AddItem(novoItem))
        {
            Console.WriteLine("Item adicionado com sucesso ao pedido.");
        }
        else
        {
            Console.WriteLine("ERRO: Não foi possível adicionar o item. O pedido pode estar cheio.");
        }
    }

    public void RemoveItem()
    {
        Console.WriteLine("== REMOVENDO ITEM A UM PEDIDO ==");
        var pedido = SearchOrder();
        if (pedido.IsEmpty())
        {
            Console.WriteLine($"ERRO: Pedido não encontrado.");
            return;
        }
        
        Console.WriteLine(pedido.OrderData());
        int id = ReadInt("Insira o Id do item que deseja remover: ");
        if (pedido.RemoveItem(new Item(id)))
        {
            Console.WriteLine(Restaurant.AddOrder(pedido)
                ? "Item removido com sucesso."
                : "ERRO: Erro ao atualizar o pedido.");
        }
        else
        {
            Console.WriteLine("ERRO: Erro ao remover item.");
        }
    }

    public void FindOrder()
    {
        Console.WriteLine("== PROCURANDO UM PEDIDO ==");
        var pedido = SearchOrder();
        if (pedido.IsEmpty())
        {
            Console.WriteLine($"ERRO: Pedido não encontrado.");
            return;
        }
        Console.WriteLine(pedido.OrderData());
    }

    public void CancelOrder()
    {
        Console.WriteLine("== CANCELANDO UM PEDIDO ==");
        var pedido = SearchOrder();
        if (pedido.IsEmpty())
        {
            Console.WriteLine($"ERRO: Pedido não encontrado.");
            return;
        }

        if (Restaurant.CancelOrder(pedido))
        {
            Console.WriteLine("Pedido removido com sucesso.");
        }
        else
        {
            Console.WriteLine("ERRO: Erro ao remover pedido.");
        }
    }

    public void ShowOrders()
    {
        Console.WriteLine("== MOSTRANDO PEDIDOS ==");
        for (int i = 0; i < 50; i++)
        {
            if (!Restaurant.Orders[i].IsEmpty())
            {
                Console.WriteLine(Restaurant.Orders[i].OrderData());
            }
        }
    }
    
    private double ReadDouble(string message)
    {
        double valor;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine()?.Replace('.',','), out valor))
            {
                return valor;
            }
            Console.WriteLine("Entrada inválida. Por favor, digite um número válido.");
        }
    }

    private int ReadInt(string message)
    {
        int valor;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out valor))
            {
                return valor;
            }
            Console.WriteLine("Entrada inválida. Por favor, digite um número válido.");
        }
    }

    private Order SearchOrder()
    {
        int idPedido = ReadInt("Insira o Id do pedido: ");
        var findPedido = new Order(idPedido);
        return Restaurant.FindOrder(findPedido);
    }
}
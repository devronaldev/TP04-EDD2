using System.Text;

namespace TP04_EDD2.Models;

public class Order
{
    public int Id { get; set; }
    public string ClientName { get; set; }
    public Item[] Items { get; set; }
    
    public Order(int id, string clientName)
    {
        PopulateItems();
        Id = id;
        ClientName = clientName;
    }

    public Order() : this(-1, "")
    {
        
    }

    public Order(int id) : this(id, "")
    {
        
    }
    
    public Order(string clientName): this(-1, clientName)
    {

    }

    private void PopulateItems()
    {
        Items = new Item[10];
        for (int i = 0; i < 10; i++)
        {
            Items[i] = new Item();
        }
    }

    public bool AddItem(Item itemAdded)
    {
        for (int i = 0; i < 10; i++)
        {
            if (Items[i].IsEmpty())
            {
                var item = new Item(i,  itemAdded.Description, itemAdded.Price);
                Items[i] = item;
                return true;
            }
        }
        return false;
    }

    public bool RemoveItem(Item item)
    {
        for (int i = 0; i < 10; i++)
        {
            if (Items[i].Equals(item))
            {
                Items[i] = new  Item();
                return true;
            }
        }
        return false;
    }

    public string OrderData()
    {
        var str = new StringBuilder();
        str.AppendLine($"== PEDIDO {Id}: {ClientName} ==");
        for (int i = 0; i < 10; i++)
        {
            str.AppendLine($"Item {i}: {Items[i].Description} - R$ {Items[i].Price}");
        }
        
        str.AppendLine($"TOTAL: R${OrderPrice()}" );
        return str.ToString();
    }

    public double OrderPrice()
    {
        var price = 0.0;

        for (int i = 0; i < 10; i++)
        {
            price += Items[i].Price;
        }
        
        return price;
    }

    public bool Equals(Order order)
    {
        return Id == order.Id;
    }

    public bool IsEmpty()
    {
        if (this.Id == -1)
        {
            return true;
        }
        return false;
    }
}
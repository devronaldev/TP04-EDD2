using System.Reflection.Metadata.Ecma335;

namespace TP04_EDD2.Models;

public class Restaurant
{
    public int NextOrder { get; set; }
    public Order[] Orders { get; set; }

    public Restaurant()
    {
        Orders = new Order[50];
        for (int i = 0; i < 50; i++)
        {
            Orders[i] = new Order();
        }
        NextOrder = 0;
    }

    public bool AddOrder(Order order)
    {
        for (int i = 0; i < 50; i++)
        {
            if (!Orders[i].IsEmpty() && Orders[i].Equals(order))
            {
                Orders[i] = order;
                return true;
            }
        }
        
        for (int i = 0; i < 50; i++)
        {
            if (Orders[i].IsEmpty())
            {
                Orders[i] = new Order(i, order.ClientName);
                return true;
            }
        }
        return false;
    }

    public Order FindOrder(Order order)
    {
        var found = new Order();
        for (int i = 0; i < 50; i++)
        {
            if (Orders[i].Equals(order))
            {
                found = Orders[i];
                break;
            }
        }
        return found;
    }

    public bool CancelOrder(Order order)
    {
        for (int i = 0; i < 50; i++)
        {
            if (Orders[i].Equals(order))
            {
                Orders[i] = new Order();
                return true;
            }
        }
        return false;
    }
}
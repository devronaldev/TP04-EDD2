namespace TP04_EDD2.Models;

public class Item
{
    public int Id { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }

    public Item(int id = -1, string description = "", double price = 0.0)
    {
        Description = description;
        Price = price;
        Id = id;
    }
    
    public Item() : this(- 1, "", 0)
    {
        
    }

    public Item(int id) : this(id, "", 0)
    {

    }

    public bool IsEmpty()
    {
        if (Id == -1)
        {
            return true;
        }
        return false;
    }

    public bool Equals(Item item)
    {
        return Id == item.Id;
    }
}
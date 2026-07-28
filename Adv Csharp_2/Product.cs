namespace Adv_Csharp_2;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }

    public Product(int id, string name, string category,
                   double price, int stock)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
    }

    public override string ToString()
        => $"{Name} ({Category}) - ${Price} | Stock: {Stock}";
}

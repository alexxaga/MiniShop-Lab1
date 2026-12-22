namespace MiniShop;
 
public sealed class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }
 
    public Product(string name, decimal price, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Empty name", nameof(name));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        Name = name;
        Price = price;
        Quantity = quantity;
    }
 
    public decimal Total() => Price * Quantity;
}

namespace MiniShop;
 
public sealed class Order
{
    private readonly List<Product> products = new();
    public void Add(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        products.Add(product);
    }
 
    public decimal Subtotal()
    {
        if (products.Count == 0)
            throw new InvalidOperationException("Empty order");
        decimal total = 0;
        foreach (var product in products)
            total += product.Total();
        return total;
    }
}

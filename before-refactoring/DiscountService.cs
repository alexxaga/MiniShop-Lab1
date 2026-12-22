namespace MiniShop;
 
 
public sealed class DiscountService
{
    public decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal < 0)
            throw new ArgumentOutOfRangeException(nameof(subtotal));
        if (subtotal >= 1000m)
            return subtotal * 0.10m;
        return 0m;
    }
}

namespace MiniShop;
 
public sealed class OrderService
{
    private readonly DiscountService discounts = new();
    public decimal Checkout(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        decimal subtotal = order.Subtotal();
        decimal discount = discounts.CalculateDiscount(subtotal);
        if (discount < 0 || discount > subtotal)
            throw new InvalidOperationException("Invalid discount");
        return subtotal - discount;
    }
}

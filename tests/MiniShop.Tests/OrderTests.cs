using Xunit;
using Moq;
using MiniShop;
 
namespace MiniShop.Tests;
 
public class OrderTests
{
    [Fact, Trait("Stage", "Initial")]
    public void NormalOrder()
    {
        var product = new Product("Book", 200m, 2);
        Assert.Equal("Book", product.Name);
        Assert.Equal(200m, product.Price);
        Assert.Equal(2, product.Quantity);
        var order = new Order();
        order.Add(product);
        order.Add(new Product("Pen", 50m, 2));
        Assert.Equal(500m, new OrderService(new DiscountService()).Checkout(order));
    }
 
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidPrice(int price) => Assert.Throws<ArgumentOutOfRangeException>(
        () => new Product("Book", price, 1));
 
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidQuantity(int quantity) => Assert.Throws<ArgumentOutOfRangeException>(
        () => new Product("Book", 1m, quantity));
 
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void InvalidName(string? name) => Assert.Throws<ArgumentException>(
        () => new Product(name!, 1m, 1));
 
    [Fact]
    public void EmptyOrder() => Assert.Throws<InvalidOperationException>(
        () => new Order().Subtotal());
 
    [Fact]
    public void NullProduct() => Assert.Throws<ArgumentNullException>(
        () => new Order().Add(null!));
 
    [Theory]
    [InlineData(999, 0)]
    [InlineData(1000, 100)]
    [InlineData(2000, 200)]
    [InlineData(0, 0)]
    public void DiscountBoundaries(int subtotal, int discount) => Assert.Equal(
        (decimal)discount, new DiscountService().CalculateDiscount(subtotal));
 
    [Fact]
    public void NegativeSubtotal() => Assert.Throws<ArgumentOutOfRangeException>(
        () => new DiscountService().CalculateDiscount(-1m));
 
    [Fact]
    public void MockDiscount()
    {
        var mock = new Mock<IDiscountService>(MockBehavior.Strict);
        mock.Setup(x => x.CalculateDiscount(500m)).Returns(50m);
        Assert.Equal(450m, new OrderService(mock.Object).Checkout(CreateOrder()));
        mock.Verify(x => x.CalculateDiscount(500m), Times.Once);
    }
 
    [Theory]
    [InlineData(-1)]
    [InlineData(501)]
    public void InvalidMockDiscount(int discount)
    {
        var mock = new Mock<IDiscountService>();
        mock.Setup(x => x.CalculateDiscount(500m)).Returns((decimal)discount);
        Assert.Throws<InvalidOperationException>(
            () => new OrderService(mock.Object).Checkout(CreateOrder()));
    }
 
    [Fact]
    public void NullDependency() => Assert.Throws<ArgumentNullException>(
        () => new OrderService(null!));
 
    [Fact]
    public void NullOrder() => Assert.Throws<ArgumentNullException>(
        () => new OrderService(new DiscountService()).Checkout(null!));
 
    [Fact]
    public void DependencyFailure()
    {
        var mock = new Mock<IDiscountService>();
        mock.Setup(x => x.CalculateDiscount(500m)).Throws<InvalidOperationException>();
        Assert.Throws<InvalidOperationException>(
            () => new OrderService(mock.Object).Checkout(CreateOrder()));
    }
 
    private static Order CreateOrder()
    {
        var order = new Order();
        order.Add(new Product("Book", 500m, 1));
        return order;
    }
}

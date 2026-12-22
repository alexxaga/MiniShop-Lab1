using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;
using MiniShop;
 
namespace MiniShop.Tests;
 
public class PerformanceTests(ITestOutputHelper output)
{
    [Fact, Trait("Stage", "Performance")]
    public void CheckoutPerformance()
    {
        var order = new Order();
        order.Add(new Product("Book", 100m, 10));
        var service = new OrderService(new DiscountService());
        for (int i = 0; i < 1000; i++) service.Checkout(order);
        const int count = 100000;
        decimal total = 0;
        var timer = Stopwatch.StartNew();
        for (int i = 0; i < count; i++) total += service.Checkout(order);
        timer.Stop();
        Assert.Equal(900m * count, total);
        output.WriteLine($"Operations: {count}; elapsed: {timer.Elapsed.TotalMilliseconds:F3} ms; average: {timer.Elapsed.TotalMilliseconds * 1000 / count:F3} us");
    }
}

using OrderEngine.App.Engine;
using OrderEngine.App.Models;

namespace OrderEngine.Tests;

public class OrderBookTests
{
    [Fact]
    public void NewOrder_ExactMatch_CreatesTrade()
    {
        var book = new OrderBook();
        book.NewOrder(new Order("S1", Side.Sell, 100m, 10));
        book.NewOrder(new Order("B1", Side.Buy, 100m, 10));

        Assert.Single(book.Trades);
        Assert.Equal(10, book.Trades[0].Quantity);
        Assert.Equal(100m, book.Trades[0].Price);
    }

    [Fact]
    public void NewOrder_PartialFill_LeavesRemainder()
    {
        var book = new OrderBook();
        book.NewOrder(new Order("S1", Side.Sell, 100m, 10));
        book.NewOrder(new Order("B1", Side.Buy, 100m, 6));

        Assert.Single(book.Trades);
        Assert.Equal(6, book.Trades[0].Quantity);
    }

    [Fact]
    public void NewOrder_NoMatch_WhenPriceTooLow()
    {
        var book = new OrderBook();
        book.NewOrder(new Order("S1", Side.Sell, 105m, 10));
        book.NewOrder(new Order("B1", Side.Buy, 100m, 10));

        Assert.Empty(book.Trades);
    }

    [Fact]
    public void CancelOrder_RemovesFromBook()
    {
        var book = new OrderBook();
        book.NewOrder(new Order("S1", Side.Sell, 100m, 10));
        var result = book.CancelOrder("S1");

        Assert.True(result);
    }

    [Fact]
    public void CancelOrder_NonExistent_ReturnsFalse()
    {
        var book = new OrderBook();
        Assert.False(book.CancelOrder("INVALID"));
    }

    [Fact]
    public void ModifyOrder_ChangesPrice_AndMatches()
    {
        var book = new OrderBook();
        book.NewOrder(new Order("S1", Side.Sell, 100m, 10));
        book.NewOrder(new Order("B1", Side.Buy, 95m, 10)); // no match
        book.ModifyOrder("B1", 100m, 10); // now matches

        Assert.Single(book.Trades);
    }

    [Fact]
    public void TimePriority_FirstOrderFilledFirst()
    {
        var book = new OrderBook();
        book.NewOrder(new Order("S1", Side.Sell, 100m, 5));
        book.NewOrder(new Order("S2", Side.Sell, 100m, 5));
        book.NewOrder(new Order("B1", Side.Buy, 100m, 5));

        Assert.Single(book.Trades);
        Assert.Equal("S1", book.Trades[0].SellOrderId); // S1 was first
    }
}
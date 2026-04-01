using OrderEngine.App.Models;

namespace OrderEngine.App.Engine;

public class OrderBook
{
    // Buy side: highest price first
    private readonly SortedDictionary<decimal, Queue<Order>> _bids =
        new(Comparer<decimal>.Create((a, b) => b.CompareTo(a)));

    // Sell side: lowest price first
    private readonly SortedDictionary<decimal, Queue<Order>> _asks =
        new();

    // Fast lookup by orderId
    private readonly Dictionary<string, Order> _orders = new();

    public List<Trade> Trades { get; } = new();

    public void NewOrder(Order order)
    {
        _orders[order.OrderId] = order;

        if (order.Side == Side.Buy)
            Match(order, _asks);
        else
            Match(order, _bids);

        // If not fully filled, add to book
        if (order.Status != OrderStatus.Filled)
            AddToBook(order);
    }

    public bool CancelOrder(string orderId)
    {
        if (!_orders.TryGetValue(orderId, out var order)) return false;
        if (order.Status == OrderStatus.Filled || order.Status == OrderStatus.Cancelled) return false;

        order.Status = OrderStatus.Cancelled;
        _orders.Remove(orderId);
        return true;
    }

    public bool ModifyOrder(string orderId, decimal newPrice, int newQuantity)
    {
        if (!_orders.TryGetValue(orderId, out var order)) return false;
        if (order.Status == OrderStatus.Filled || order.Status == OrderStatus.Cancelled) return false;

        // Modify = cancel + new order (loses time priority)
        CancelOrder(orderId);

        var modified = new Order(orderId, order.Side, newPrice, newQuantity);
        NewOrder(modified);
        return true;
    }

    public void Print()
{
    Console.WriteLine("=== ORDER BOOK ===");
    Console.WriteLine("ASKS:");
    foreach (var level in _asks.Reverse())
        foreach (var o in level.Value.Where(o => o.Status != OrderStatus.Cancelled))
            Console.WriteLine($"  {o.OrderId} SELL {o.Quantity}@{o.Price}");

    Console.WriteLine("BIDS:");
    foreach (var level in _bids)
        foreach (var o in level.Value.Where(o => o.Status != OrderStatus.Cancelled))
            Console.WriteLine($"  {o.OrderId} BUY {o.Quantity}@{o.Price}");

    Console.WriteLine("TRADES:");
    foreach (var t in Trades)
        Console.WriteLine($"  {t.BuyOrderId} x {t.SellOrderId} {t.Quantity}@{t.Price}");
}

    private void Match(Order incoming, SortedDictionary<decimal, Queue<Order>> oppositeSide)
    {
        foreach (var level in oppositeSide.ToList())
        {
            if (incoming.Quantity == 0) break;

            bool priceMatches = incoming.Side == Side.Buy
                ? incoming.Price >= level.Key
                : incoming.Price <= level.Key;

            if (!priceMatches) break;

            while (level.Value.Count > 0 && incoming.Quantity > 0)
            {
                var resting = level.Value.Peek();
                if (resting.Status == OrderStatus.Cancelled)
                {
                    level.Value.Dequeue();
                    continue;
                }

                int fillQty = Math.Min(incoming.Quantity, resting.Quantity);
                incoming.Quantity -= fillQty;
                incoming.FilledQuantity += fillQty;
                resting.Quantity -= fillQty;
                resting.FilledQuantity += fillQty;

                incoming.Status = incoming.Quantity == 0 ? OrderStatus.Filled : OrderStatus.PartiallyFilled;
                resting.Status = resting.Quantity == 0 ? OrderStatus.Filled : OrderStatus.PartiallyFilled;

                Trades.Add(new Trade(
                    incoming.Side == Side.Buy ? incoming.OrderId : resting.OrderId,
                    incoming.Side == Side.Sell ? incoming.OrderId : resting.OrderId,
                    level.Key,
                    fillQty,
                    DateTime.UtcNow
                ));

                if (resting.Quantity == 0)
                {
                    level.Value.Dequeue();
                    _orders.Remove(resting.OrderId);
                }
            }

            if (level.Value.Count == 0)
                oppositeSide.Remove(level.Key);
        }
    }

    private void AddToBook(Order order)
    {
        var side = order.Side == Side.Buy ? _bids : _asks;
        if (!side.ContainsKey(order.Price))
            side[order.Price] = new Queue<Order>();
        side[order.Price].Enqueue(order);
    }
}
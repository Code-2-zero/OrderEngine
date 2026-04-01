using System.Collections.Concurrent;
using OrderEngine.App.Models;

namespace OrderEngine.App.Engine;

public class ConcurrentOrderProcessor : IDisposable
{
    private readonly OrderBook _orderBook = new();
    private readonly BlockingCollection<Action> _queue = new(boundedCapacity: 1000);
    private readonly Thread _consumerThread;
    private bool _disposed = false;

    public IReadOnlyList<Trade> Trades => _orderBook.Trades;

    public ConcurrentOrderProcessor()
    {
        _consumerThread = new Thread(Consume)
        {
            IsBackground = true,
            Name = "OrderProcessor"
        };
        _consumerThread.Start();
    }

    // Producer: called from any thread
    public void SubmitNewOrder(Order order) =>
        _queue.Add(() => _orderBook.NewOrder(order));

    public void SubmitCancel(string orderId) =>
        _queue.Add(() => _orderBook.CancelOrder(orderId));

    public void SubmitModify(string orderId, decimal newPrice, int newQty) =>
        _queue.Add(() => _orderBook.ModifyOrder(orderId, newPrice, newQty));

    public void SubmitPrint() =>
        _queue.Add(() => _orderBook.Print());

    // Consumer: runs on dedicated thread
    private void Consume()
    {
        foreach (var action in _queue.GetConsumingEnumerable())
        {
            try { action(); }
            catch (Exception ex)
            {
                Console.WriteLine($"[OrderProcessor ERROR] {ex.Message}");
            }
        }
    }

    // Graceful shutdown — wait for all queued orders to finish
    public void Complete()
    {
        _queue.CompleteAdding();
        _consumerThread.Join();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _queue.Dispose();
            _disposed = true;
        }
    }
}
using OrderEngine.App.Engine;
using OrderEngine.App.Models;

// ── Order Book Demo ──────────────────────────────────────────
Console.WriteLine("====== ORDER MATCHING ENGINE ======\n");

var book = new OrderBook();

book.NewOrder(new Order("O1", Side.Sell, 100m, 10));
book.NewOrder(new Order("O2", Side.Sell, 101m, 5));
book.NewOrder(new Order("O3", Side.Buy,  99m,  7));
book.NewOrder(new Order("O4", Side.Buy,  100m, 8)); // should match with O1

book.Print();

Console.WriteLine("\n-- Cancel O2 --");
book.CancelOrder("O2");
book.Print();

Console.WriteLine("\n-- Modify O3: price=100, qty=3 --");
book.ModifyOrder("O3", 100m, 3);
book.Print();

// ── Position & PnL Demo ──────────────────────────────────────
Console.WriteLine("\n====== POSITION & PNL ENGINE ======\n");

var position = new PositionEngine();

position.Fill(Side.Buy,  10, 100m);
position.Fill(Side.Buy,   5, 102m);
position.Fill(Side.Sell,  8, 105m);
position.UpdateMarketPrice(106m);

position.Print();

// ── Concurrent Producer-Consumer Demo ────────────────────────
Console.WriteLine("\n====== CONCURRENT ORDER PROCESSOR ======\n");

using var processor = new ConcurrentOrderProcessor();

// Simulate multiple producers on different threads
var producer1 = Task.Run(() =>
{
    processor.SubmitNewOrder(new Order("C1", Side.Sell, 100m, 10));
    processor.SubmitNewOrder(new Order("C2", Side.Sell, 101m, 5));
});

var producer2 = Task.Run(() =>
{
    processor.SubmitNewOrder(new Order("C3", Side.Buy, 100m, 8));
    processor.SubmitNewOrder(new Order("C4", Side.Buy, 101m, 5));
});

// Wait for both producers to finish submitting
await Task.WhenAll(producer1, producer2);

// Signal no more orders + wait for consumer to drain the queue

processor.SubmitPrint();
processor.Complete();

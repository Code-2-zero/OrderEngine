namespace OrderEngine.App.Models;

public enum Side { Buy, Sell }
public enum OrderStatus { Open, PartiallyFilled, Filled, Cancelled }

public class Order
{
    public string OrderId { get; init; }
    public Side Side { get; init; }
    public decimal Price { get; init; }
    public int Quantity { get; set; }
    public int FilledQuantity { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime Timestamp { get; init; }

    public Order(string orderId, Side side, decimal price, int quantity)
    {
        OrderId = orderId;
        Side = side;
        Price = price;
        Quantity = quantity;
        Status = OrderStatus.Open;
        Timestamp = DateTime.UtcNow;
    }
}
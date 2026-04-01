namespace OrderEngine.App.Models;

public record Trade(
    string BuyOrderId,
    string SellOrderId,
    decimal Price,
    int Quantity,
    DateTime Timestamp
);